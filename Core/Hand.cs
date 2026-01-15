// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                              HAND.CS                                      ║
// ║                     Žaidėjo/Dalintojo rankos klasė                        ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Ši klasė reprezentuoja žaidėjo arba dalintojo ranką (kortų rinkinį).
//   Valdo kortų pridėjimą, šalinimą ir skaičiuoja blackjack vertę.
//
// PAGRINDINĖS FUNKCIJOS:
//   - Kortų kolekcijos valdymas (AddCard, RemoveAt, Clear)
//   - Vertės skaičiavimas su automatine tūzo konversija (GetValue)
//   - Būsenos tikrinimas (IsBust, IsBlackjack, IsSoft, CanSplit)
//
// SUSIJĘ FAILAI:
//   - Card.cs (kortos objektai saugomi čia)
//   - Player.cs (žaidėjas turi Hand objektą)
//   - Dealer.cs (dalintojas turi Hand objektą)
//
// ═══════════════════════════════════════════════════════════════════════════════

namespace Blackjack.Core
{
    // ═══════════════════════════════════════════════════════════════════════════
    // KLASĖ: HAND (RANKA)
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Blackjack rankos klasė - valdo kortų kolekciją ir skaičiuoja vertę.
    /// </summary>
    /// <remarks>
    /// SVARBU - TŪZO LOGIKA:
    /// Tūzas gali būti 1 arba 11. Metodas GetValue() automatiškai parenka
    /// optimalią vertę (kuo arčiau 21, bet neviršijant).
    /// 
    /// SOFT vs HARD RANKA:
    /// - Soft ranka: turi tūzą skaičiuojamą kaip 11 (pvz., A-6 = Soft 17)
    /// - Hard ranka: neturi tūzo arba tūzas skaičiuojamas kaip 1
    /// 
    /// NAUDOJIMO PAVYZDYS:
    /// <code>
    /// var hand = new Hand();
    /// hand.AddCard(new Card(Suit.Hearts, Rank.Ace));   // A♥
    /// hand.AddCard(new Card(Suit.Spades, Rank.Six));   // 6♠
    /// 
    /// int value = hand.GetValue();    // 17 (Soft 17)
    /// bool soft = hand.IsSoft();      // true
    /// 
    /// hand.AddCard(new Card(Suit.Clubs, Rank.Eight));  // 8♣
    /// value = hand.GetValue();        // 15 (A=1, 6+8=14, bendrai 15)
    /// soft = hand.IsSoft();           // false (tūzas tapo 1)
    /// </code>
    /// </remarks>
    public class Hand
    {
        // ───────────────────────────────────────────────────────────────────────
        // PRIVATŪS LAUKAI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Kortų sąrašas rankoje.
        /// Privatus, prieinamas tik per Cards savybę (read-only).
        /// </summary>
        private readonly List<Card> cards;

        // ───────────────────────────────────────────────────────────────────────
        // KONSTRUKTORIUS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria naują tuščią ranką.
        /// </summary>
        public Hand()
        {
            cards = [];
        }

        // ───────────────────────────────────────────────────────────────────────
        // SAVYBĖS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Tik skaitymui skirtas kortų sąrašas.
        /// Neleidžia išoriniam kodui tiesiogiai modifikuoti kolekciją.
        /// </summary>
        public IReadOnlyList<Card> Cards => cards.AsReadOnly();

        /// <summary>
        /// Kortų skaičius rankoje.
        /// </summary>
        public int CardCount => cards.Count;

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: AddCard
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Prideda kortą į ranką.
        /// </summary>
        /// <param name="card">Korta pridėjimui</param>
        /// <remarks>
        /// Korta pridedama į sąrašo galą.
        /// Naudojama: dalinant kortas, hit veiksmo metu.
        /// </remarks>
        public void AddCard(Card card)
        {
            cards.Add(card);
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: Clear
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Išvalo visas kortas iš rankos.
        /// </summary>
        /// <remarks>
        /// Naudojama: naujo raundo pradžioje, paruošiant ranką naujam žaidimui.
        /// </remarks>
        public void Clear()
        {
            cards.Clear();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: RemoveAt
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Pašalina kortą pagal indeksą.
        /// </summary>
        /// <param name="index">Kortos indeksas (0-based)</param>
        /// <remarks>
        /// NAUDOJIMAS: Split veiksmo metu.
        /// Kai žaidėjas splitina porą, antra korta (index=1) perkeliama
        /// į naują split ranką.
        /// 
        /// SAUGUMAS: Metodas tikrina ar indeksas validus prieš šalinimą.
        /// </remarks>
        public void RemoveAt(int index)
        {
            if (index >= 0 && index < cards.Count)
                cards.RemoveAt(index);
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: GetValue
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Skaičiuoja geriausią (optimalią) blackjack vertę.
        /// </summary>
        /// <returns>Optimali rankos vertė (1-21 arba daugiau jei bust)</returns>
        /// <remarks>
        /// ALGORITMAS:
        /// 1. Susumuoja visų atvirų kortų vertes (tūzas = 11)
        /// 2. Jei vertė > 21 ir yra tūzų, konvertuoja juos į 1
        ///    (atima 10 už kiekvieną tūzą kol vertė <= 21 arba tūzų nelieka)
        /// 
        /// UŽDENGTŲ KORTŲ IGNORAVIMAS:
        /// Uždengtos kortos (IsFaceDown = true) neįtraukiamos į skaičiavimą.
        /// Tai svarbu dalintojo rankai, kur hole card matoma tik raundo pabaigoje.
        /// 
        /// PAVYZDYS:
        /// - A + 6 = 17 (soft 17, tūzas = 11)
        /// - A + 6 + 8 = 15 (tūzas tapo 1, nes 11+6+8=25 > 21)
        /// - A + A + 9 = 21 (vienas tūzas = 11, kitas = 1)
        /// </remarks>
        public int GetValue()
        {
            int value = 0;
            int aces = 0;

            // ───────────────────────────────────────────────────────────────────
            // ŽINGSNIS 1: Susumuoti visų atvirų kortų vertes
            // ───────────────────────────────────────────────────────────────────
            foreach (var card in cards)
            {
                // Ignoruojame uždengtas kortas
                if (!card.IsFaceDown)
                {
                    value += card.GetValue();

                    // Skaičiuojame tūzus atskirai (gali reikėti konvertuoti)
                    if (card.Rank == Rank.Ace)
                        aces++;
                }
            }

            // ───────────────────────────────────────────────────────────────────
            // ŽINGSNIS 2: Konvertuoti tūzus jei reikia
            // ───────────────────────────────────────────────────────────────────
            // Kiekvienas tūzas gali būti 11 arba 1.
            // Jei viršijame 21, konvertuojame tūzus iš 11 į 1 (atimame 10).
            while (value > 21 && aces > 0)
            {
                value -= 10;  // Tūzas: 11 → 1 (skirtumas = 10)
                aces--;
            }

            return value;
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: IsBust
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Tikrina ar ranka "bust" (peršoko 21).
        /// </summary>
        /// <returns>true jei vertė > 21, false jei ne</returns>
        /// <remarks>
        /// Bust reiškia automatinį pralaimėjimą.
        /// </remarks>
        public bool IsBust()
        {
            return GetValue() > 21;
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: IsBlackjack
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Tikrina ar tai natūralus Blackjack.
        /// </summary>
        /// <returns>true jei blackjack (21 su 2 kortomis)</returns>
        /// <remarks>
        /// BLACKJACK SĄLYGOS:
        /// - Tiksliai 2 kortos
        /// - Bendra vertė = 21
        /// - Praktiškai: Ace + 10-vertės korta (10, J, Q, K)
        /// 
        /// SVARBU: Blackjack išmoka yra 3:2, o ne 1:1 kaip įprastas laimėjimas.
        /// </remarks>
        public bool IsBlackjack()
        {
            return cards.Count == 2 && GetValue() == 21;
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: IsBlackjackIgnoreFaceDown
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Tikrina blackjack ignoruojant uždengtų kortų būseną.
        /// </summary>
        /// <returns>true jei blackjack (nepriklausomai ar kortos uždengtos)</returns>
        /// <remarks>
        /// NAUDOJIMAS:
        /// Pradinio dalinimo metu reikia patikrinti ar dalintojas turi
        /// blackjack, nors jo hole card dar uždengta.
        /// 
        /// Šis metodas skaičiuoja VISŲ kortų vertę, nepriklausomai
        /// nuo IsFaceDown būsenos.
        /// </remarks>
        public bool IsBlackjackIgnoreFaceDown()
        {
            if (cards.Count != 2) return false;

            // Skaičiuojam vertę ignoruodami uždengtų kortų būseną
            int value = 0;
            foreach (var card in cards)
            {
                if (card.Rank == Rank.Ace)
                    value += 11;
                else if (card.Rank >= Rank.Jack)
                    value += 10;
                else
                    value += (int)card.Rank;
            }

            return value == 21;
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: CanSplit
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Tikrina ar galima splitinti ranką.
        /// </summary>
        /// <returns>true jei galima split, false jei ne</returns>
        /// <remarks>
        /// SPLIT SĄLYGOS:
        /// - Tiksliai 2 kortos rankoje
        /// - Kortos sudaro porą (tikrinama per Card.IsPairWith)
        /// 
        /// POROS APIBRĖŽIMAS:
        /// - Vienodo rango kortos (pvz., 8-8, A-A)
        /// - ARBA visos 10-vertės kortos (10-J, Q-K, ir t.t.)
        /// </remarks>
        public bool CanSplit()
        {
            if (cards.Count != 2) return false;
            return cards[0].IsPairWith(cards[1]);
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: IsSoft
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Tikrina ar tai "soft" ranka.
        /// </summary>
        /// <returns>true jei soft, false jei hard</returns>
        /// <remarks>
        /// SOFT RANKA:
        /// Ranka su tūzu, kuris skaičiuojamas kaip 11 (ne 1).
        /// Soft ranką galima saugiai hit'inti, nes tūzas gali tapti 1.
        /// 
        /// PAVYZDŽIAI:
        /// - A + 6 = Soft 17 (tūzas = 11) → IsSoft() = true
        /// - A + 6 + 8 = Hard 15 (tūzas = 1) → IsSoft() = false
        /// - A + A + 9 = 21 (vienas A=11, kitas A=1) → IsSoft() = true
        /// 
        /// ALGORITMAS:
        /// 1. Jei nėra tūzų → tikrai hard
        /// 2. Skaičiuojame "hard" vertę (visi tūzai = 1)
        /// 3. Jei GetValue() != hard vertė IR GetValue() <= 21 → soft
        /// </remarks>
        public bool IsSoft()
        {
            // Jei nėra tūzų - tikrai ne soft
            if (!cards.Any(c => c.Rank == Rank.Ace)) return false;

            // Skaičiuojam "hard" vertę (visi tūzai = 1)
            int hardValue = 0;
            foreach (var card in cards)
            {
                if (card.Rank == Rank.Ace)
                    hardValue += 1;
                else if (card.Rank >= Rank.Jack)
                    hardValue += 10;
                else
                    hardValue += (int)card.Rank;
            }

            // Jei GetValue() skiriasi nuo hard vertės IR neviršija 21 - tai soft
            return GetValue() != hardValue && GetValue() <= 21;
        }
    }
}
