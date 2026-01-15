// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                              SHOE.CS                                      ║
// ║                     Kortų batas (6 kaladžių konteineris)                  ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Ši klasė reprezentuoja kortų batą (shoe) - daugelio kaladžių konteinerį,
//   naudojamą profesionaliame blackjack žaidime.
//
// PAGRINDINĖS FUNKCIJOS:
//   - 6 kaladžių (312 kortų) valdymas
//   - Fisher-Yates maišymo algoritmas
//   - Cutting card (pjovimo kortos) mechanizmas
//   - Live kortų skaičiavimas (card counting display)
//
// KONFIGŪRACIJA:
//   Penetration (cutting card pozicija) nustatoma Initialize() metode.
//   Žiūrėti eilutę su "cuttingCardPosition = (int)(cards.Count * X.XX);"
//
// SUSIJĘ FAILAI:
//   - Card.cs (kortos objektai saugomi čia)
//   - GameController.cs (naudoja Shoe kortų dalinimui)
//   - Constants/GameSettings.cs (PENETRATION konstanta)
//
// ═══════════════════════════════════════════════════════════════════════════════

using Blackjack.Constants;

namespace Blackjack.Core
{
    // ═══════════════════════════════════════════════════════════════════════════
    // KLASĖ: SHOE (KORTŲ BATAS)
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Kortų batas - 6 kaladžių konteineris su Fisher-Yates maišymu
    /// ir raudonąja pjovimo korta (cutting card).
    /// </summary>
    /// <remarks>
    /// PENETRATION KONCEPCIJA:
    /// Penetration nustato, kiek kortų bus panaudota prieš maišymą.
    /// Pvz., 75% penetration = 234 kortos bus išdalintos iš 312.
    /// 
    /// CUTTING CARD:
    /// Raudonoji korta įdedama į batą ties penetration pozicija.
    /// Kai ji pasiekiama, dabarinis raundas užbaigiamas ir batas
    /// maišomas iš naujo.
    /// 
    /// CARD COUNTING:
    /// Klasė seka kiek kurių kortų liko bate. Ši informacija
    /// rodoma žaidimo UI kairėje pusėje.
    /// </remarks>
    public class Shoe
    {
        // ───────────────────────────────────────────────────────────────────────
        // PRIVATŪS LAUKAI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Kortų sąrašas bate.
        /// 6 kaladės × 52 kortos = 312 kortų.
        /// </summary>
        private readonly List<Card> cards;

        /// <summary>
        /// Dabartinės kortos indeksas (kur esame bate).
        /// Didėja su kiekviena ištraukta korta.
        /// </summary>
        private int currentIndex;

        /// <summary>
        /// Atsitiktinių skaičių generatorius maišymui.
        /// </summary>
        private readonly Random random;

        /// <summary>
        /// Pjovimo kortos (cutting card) pozicija bate.
        /// Kai currentIndex pasiekia šią reikšmę, batas bus maišomas.
        /// </summary>
        private int cuttingCardPosition;

        /// <summary>
        /// Kortų skaičiavimas pagal rangą.
        /// Naudojama UI kortų skaičiuoklio rodymui.
        /// </summary>
        private readonly Dictionary<Rank, int> cardCounts;

        // ───────────────────────────────────────────────────────────────────────
        // KONSTRUKTORIUS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria naują batą su nurodytu kaladžių skaičiumi.
        /// </summary>
        /// <param name="deckCount">Kaladžių skaičius (numatyta: 6)</param>
        /// <remarks>
        /// Konstruktorius automatiškai:
        /// 1. Sukuria visas kortas
        /// 2. Sumaišo batą
        /// 3. Nustato cutting card poziciją
        /// </remarks>
        public Shoe(int deckCount = 6)
        {
            random = new Random();
            cards = [];
            cardCounts = [];
            Initialize(deckCount);
        }

        // ───────────────────────────────────────────────────────────────────────
        // SAVYBĖS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Ar pjovimo korta jau pasiekta.
        /// Kai true - po šio raundo batas bus maišomas iš naujo.
        /// </summary>
        public bool CuttingCardReached { get; private set; }

        /// <summary>
        /// Pjovimo kortos pozicija bate (kortų skaičius nuo viršaus).
        /// Naudojama UI vizualizacijai.
        /// </summary>
        public int CuttingCardPosition => cuttingCardPosition;

        /// <summary>
        /// Ar rodyti pjovimo kortą UI (raudonoji linija ant shoe panelės).
        /// </summary>
        public bool CuttingCardVisible { get; set; }

        /// <summary>
        /// Likusių kortų skaičius bate.
        /// </summary>
        public int CardsRemaining => cards.Count - currentIndex;

        /// <summary>
        /// Bendras kortų skaičius bate (visada 312 su 6 kaladėmis).
        /// </summary>
        public int TotalCards => cards.Count;

        // ───────────────────────────────────────────────────────────────────────
        // PRIVATUS METODAS: Initialize
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Inicializuoja batą su nurodytų kaladžių kortomis.
        /// </summary>
        /// <param name="deckCount">Kaladžių skaičius</param>
        /// <remarks>
        /// VEIKSMAI:
        /// 1. Išvalo seną batą
        /// 2. Sukuria kortų skaičiuoklį
        /// 3. Generuoja visas kortas
        /// 4. Sumaišo
        /// 5. Nustato cutting card poziciją
        /// 
        /// ═══════════════════════════════════════════════════════════════════
        /// PENETRATION KONFIGŪRACIJA
        /// ═══════════════════════════════════════════════════════════════════
        /// 
        /// Cutting card pozicija nustatoma žemiau šiame metode.
        /// 
        /// REIKŠMĖS:
        ///   0.15 = 15% penetration (greitam testavimui)
        ///   0.50 = 50% penetration
        ///   0.75 = 75% penetration (standartinis)
        ///   0.85 = 85% penetration (gilus)
        /// 
        /// TESTAVIMUI: Naudokite mažą reikšmę (0.15) kad greitai
        /// pamatytumėte cutting card.
        /// 
        /// ═══════════════════════════════════════════════════════════════════
        /// </remarks>
        private void Initialize(int deckCount)
        {
            // ───────────────────────────────────────────────────────────────────
            // ŽINGSNIS 1: Išvalyti seną būseną
            // ───────────────────────────────────────────────────────────────────
            cards.Clear();
            currentIndex = 0;
            CuttingCardReached = false;
            CuttingCardVisible = false;

            // ───────────────────────────────────────────────────────────────────
            // ŽINGSNIS 2: Inicializuoti kortų skaičiuoklį
            // ───────────────────────────────────────────────────────────────────
            // Kiekvieno rango yra: 4 kortos × 6 kaladės = 24 kortos
            cardCounts.Clear();
            foreach (Rank rank in Enum.GetValues<Rank>())
            {
                cardCounts[rank] = deckCount * 4;
            }

            // ───────────────────────────────────────────────────────────────────
            // ŽINGSNIS 3: Sukurti visas kortas
            // ───────────────────────────────────────────────────────────────────
            for (int d = 0; d < deckCount; d++)
            {
                foreach (Suit suit in Enum.GetValues<Suit>())
                {
                    foreach (Rank rank in Enum.GetValues<Rank>())
                    {
                        cards.Add(new Card(suit, rank));
                    }
                }
            }

            // ───────────────────────────────────────────────────────────────────
            // ŽINGSNIS 4: Sumaišyti kortas
            // ───────────────────────────────────────────────────────────────────
            Shuffle();

            // ───────────────────────────────────────────────────────────────────
            // ŽINGSNIS 5: Nustatyti cutting card poziciją
            // ───────────────────────────────────────────────────────────────────
            // 
            // ╔═════════════════════════════════════════════════════════════════╗
            // ║  KEISTI ČIA: Penetration reikšmė                                ║
            // ║                                                                 ║
            // ║  Dabartinė: 0.15 (15%) - GREITAM TESTAVIMUI                    ║
            // ║                                                                 ║
            // ║  Alternatyvos:                                                  ║
            // ║    0.50 = 50% (156 kortos)                                     ║
            // ║    0.75 = 75% (234 kortos) - STANDARTINIS                      ║
            // ║    0.85 = 85% (265 kortos) - GILUS                             ║
            // ╚═════════════════════════════════════════════════════════════════╝
            //
            cuttingCardPosition = (int)(cards.Count * GameSettings.PENETRATION);
        }

        // ───────────────────────────────────────────────────────────────────────
        // VIEŠAS METODAS: Shuffle
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sumaišo kortas naudojant Fisher-Yates algoritmą.
        /// </summary>
        /// <remarks>
        /// FISHER-YATES ALGORITMAS:
        /// - Optimalus O(n) laiko sudėtingumas
        /// - Vienodas tikimybių pasiskirstymas visoms permutacijoms
        /// - Veikia in-place (nenaudoja papildomos atminties)
        /// 
        /// ALGORITMO ŽINGSNIAI:
        /// 1. Eiti nuo galo link pradžios
        /// 2. Kiekvienam elementui i pasirinkti atsitiktinį j (0 ≤ j ≤ i)
        /// 3. Sukeisti elementus i ir j vietomis
        /// </remarks>
        public void Shuffle()
        {
            int n = cards.Count;
            for (int i = n - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                // Sukeičiam kortas vietomis (tuple swap)
                (cards[j], cards[i]) = (cards[i], cards[j]);
            }
            currentIndex = 0;
        }

        // ───────────────────────────────────────────────────────────────────────
        // VIEŠAS METODAS: DrawCard
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Ištraukia kortą iš bato.
        /// </summary>
        /// <returns>Ištraukta korta</returns>
        /// <remarks>
        /// VEIKSMAI:
        /// 1. Jei kortos baigėsi - automatiškai persimaiško
        /// 2. Paima dabartinę kortą
        /// 3. Padidina indeksą
        /// 4. Atnaujina kortų skaičiuoklį
        /// 5. Tikrina ar pasiekta cutting card
        /// 
        /// CUTTING CARD LOGIKA:
        /// Kai currentIndex >= cuttingCardPosition:
        /// - CuttingCardReached tampa true
        /// - CuttingCardVisible tampa true
        /// - Po šio raundo batas bus maišomas iš naujo
        /// </remarks>
        public Card DrawCard()
        {
            // ───────────────────────────────────────────────────────────────────
            // ŽINGSNIS 1: Tikrinti ar kortos baigėsi
            // ───────────────────────────────────────────────────────────────────
            if (currentIndex >= cards.Count)
            {
                Initialize(6);
            }

            // ───────────────────────────────────────────────────────────────────
            // ŽINGSNIS 2: Ištraukti kortą
            // ───────────────────────────────────────────────────────────────────
            var card = cards[currentIndex];
            currentIndex++;

            // ───────────────────────────────────────────────────────────────────
            // ŽINGSNIS 3: Atnaujinti kortų skaičiuoklį
            // ───────────────────────────────────────────────────────────────────
            if (cardCounts.TryGetValue(card.Rank, out int count))
            {
                cardCounts[card.Rank] = count - 1;
            }

            // ───────────────────────────────────────────────────────────────────
            // ŽINGSNIS 4: Tikrinti cutting card
            // ───────────────────────────────────────────────────────────────────
            if (!CuttingCardReached && currentIndex >= cuttingCardPosition)
            {
                CuttingCardReached = true;
                CuttingCardVisible = true;
            }

            return card;
        }

        // ───────────────────────────────────────────────────────────────────────
        // VIEŠAS METODAS: ResetShoe
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Atstato batą į pradinę būseną (naujas maišymas).
        /// </summary>
        /// <remarks>
        /// Naudojama kai:
        /// - Raundas baigiasi ir CuttingCardReached = true
        /// - Žaidėjas pradeda naują sesiją
        /// </remarks>
        public void ResetShoe()
        {
            Initialize(6);
        }

        // ───────────────────────────────────────────────────────────────────────
        // VIEŠAS METODAS: GetCardCounts
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Grąžina kortų skaičių pagal rangą.
        /// </summary>
        /// <returns>Žodynas su rango → likusių kortų skaičiumi</returns>
        /// <remarks>
        /// Naudojama UI kortų skaičiuoklio rodymui (kairė pusė ekrano).
        /// Grąžina kopiją, kad išorinis kodas negalėtų modifikuoti.
        /// </remarks>
        public Dictionary<Rank, int> GetCardCounts()
        {
            return new Dictionary<Rank, int>(cardCounts);
        }
    }
}
