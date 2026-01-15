// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                              CARD.CS                                      ║
// ║                     Žaidimo kortos klasė                                  ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Ši klasė reprezentuoja vieną žaidimo kortą su visomis jos savybėmis:
//   mastis (suit), rangas (rank) ir būsena (atvira/uždengta).
//
// SKAITYMO TVARKA:
//   1. Suit enum - kortos masties tipai
//   2. Rank enum - kortos rangų tipai
//   3. Card klasė - pagrindinė kortos logika
//
// SUSIJĘ FAILAI:
//   - Hand.cs (naudoja Card objektus)
//   - Shoe.cs (generuoja Card objektus)
//
// ═══════════════════════════════════════════════════════════════════════════════

namespace Blackjack.Core
{
    // ═══════════════════════════════════════════════════════════════════════════
    // ENUM: SUIT (KORTOS MASTIS)
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Kortos mastis - apibrėžia kortos "spalvą" ir simbolį.
    /// </summary>
    /// <remarks>
    /// MASČIŲ TIPAI:
    /// - Hearts (♥) ir Diamonds (♦) - raudonos spalvos
    /// - Clubs (♣) ir Spades (♠) - juodos spalvos
    /// 
    /// NAUDOJIMAS KODE:
    /// - Spalvos nustatymui piešiant kortas
    /// - Kortos simbolio gavimui per GetSuitSymbol()
    /// </remarks>
    public enum Suit
    {
        /// <summary>Širdelės - raudona mastis (♥)</summary>
        Hearts,

        /// <summary>Bubi - raudona mastis (♦)</summary>
        Diamonds,

        /// <summary>Kryžiai - juoda mastis (♣)</summary>
        Clubs,

        /// <summary>Pikai - juoda mastis (♠)</summary>
        Spades
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // ENUM: RANK (KORTOS RANGAS)
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Kortos rangas - apibrėžia kortos vertę ir pavadinimą.
    /// </summary>
    /// <remarks>
    /// VERTĖS BLACKJACK ŽAIDIME:
    /// - Ace (Tūzas): 1 arba 11 taškų (lanksčiausia korta)
    /// - 2-10: Nominali vertė (2=2, 3=3, ..., 10=10)
    /// - Jack, Queen, King: 10 taškų kiekviena
    /// 
    /// SVARBU:
    /// Enum reikšmės (1-13) NĖRA kortos blackjack vertė!
    /// Blackjack vertę grąžina metodas GetValue().
    /// </remarks>
    public enum Rank
    {
        /// <summary>Tūzas - 1 arba 11 taškų (enum = 1)</summary>
        Ace = 1,

        /// <summary>Dvejetas - 2 taškai</summary>
        Two = 2,

        /// <summary>Trejetas - 3 taškai</summary>
        Three = 3,

        /// <summary>Ketvertas - 4 taškai</summary>
        Four = 4,

        /// <summary>Penketas - 5 taškai</summary>
        Five = 5,

        /// <summary>Šešetas - 6 taškai</summary>
        Six = 6,

        /// <summary>Septynetas - 7 taškai</summary>
        Seven = 7,

        /// <summary>Aštuonetas - 8 taškai</summary>
        Eight = 8,

        /// <summary>Devynetas - 9 taškai</summary>
        Nine = 9,

        /// <summary>Dešimtinė - 10 taškų</summary>
        Ten = 10,

        /// <summary>Berniukas (Jack) - 10 taškų (enum = 11)</summary>
        Jack = 11,

        /// <summary>Dama (Queen) - 10 taškų (enum = 12)</summary>
        Queen = 12,

        /// <summary>Karalius (King) - 10 taškų (enum = 13)</summary>
        King = 13
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // KLASĖ: CARD (KORTA)
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Žaidimo kortos klasė - reprezentuoja vieną kortą su mastimi, rangu ir būsena.
    /// </summary>
    /// <remarks>
    /// PAGRINDINĖS FUNKCIJOS:
    /// - Saugo kortos mastį ir rangą (nekeičiami po sukūrimo)
    /// - Valdo kortos būseną (atvira/uždengta)
    /// - Skaičiuoja blackjack vertę
    /// - Generuoja tekstinį/simbolinį atvaizdavimą
    /// 
    /// NAUDOJIMO PAVYZDŽIAI:
    /// <code>
    /// // Sukurti atvirą kortą
    /// var card = new Card(Suit.Hearts, Rank.Ace);
    /// 
    /// // Sukurti uždengtą kortą (dalintojo hole card)
    /// var holeCard = new Card(Suit.Spades, Rank.King, true);
    /// 
    /// // Gauti vertę
    /// int value = card.GetValue(); // 11 (Ace)
    /// 
    /// // Atidengti kortą
    /// holeCard.IsFaceDown = false;
    /// </code>
    /// </remarks>
    /// <param name="suit">Kortos mastis</param>
    /// <param name="rank">Kortos rangas</param>
    /// <param name="faceDown">Ar korta uždengta (numatyta: false - atvira)</param>
    public class Card(Suit suit, Rank rank, bool faceDown = false)
    {
        // ───────────────────────────────────────────────────────────────────────
        // SAVYBĖS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Kortos mastis (Hearts, Diamonds, Clubs, Spades).
        /// Nekeičiama po sukūrimo (get only).
        /// </summary>
        public Suit Suit { get; } = suit;

        /// <summary>
        /// Kortos rangas (Ace - King).
        /// Nekeičiamas po sukūrimo (get only).
        /// </summary>
        public Rank Rank { get; } = rank;

        /// <summary>
        /// Ar korta yra uždengta (face down).
        /// Keičiama kai reikia atidengti kortą (pvz., dalintojo hole card).
        /// </summary>
        public bool IsFaceDown { get; set; } = faceDown;

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: GetValue
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Gauna kortos blackjack vertę.
        /// </summary>
        /// <returns>
        /// Kortos taškų vertė:
        /// - Ace = 11 (vėliau gali tapti 1 jei rankos vertė viršija 21)
        /// - Jack, Queen, King = 10
        /// - Kitos kortos = nominali vertė (2-10)
        /// </returns>
        /// <remarks>
        /// PASTABA: Tūzo lanksčią vertę (1 arba 11) valdo Hand klasė,
        /// čia visada grąžinama 11.
        /// </remarks>
        public int GetValue()
        {
            // Tūzas pradžioje laikomas 11 (soft value)
            if (Rank == Rank.Ace) return 11;

            // Figūrinės kortos (Jack, Queen, King) = 10
            if (Rank >= Rank.Jack) return 10;

            // Skaitinės kortos = nominali vertė
            return (int)Rank;
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: GetSuitSymbol
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Gauna masties Unicode simbolį.
        /// </summary>
        /// <returns>
        /// Masties simbolis:
        /// - Hearts = ♥
        /// - Diamonds = ♦
        /// - Clubs = ♣
        /// - Spades = ♠
        /// </returns>
        public string GetSuitSymbol()
        {
            return Suit switch
            {
                Suit.Hearts => "♥",
                Suit.Diamonds => "♦",
                Suit.Clubs => "♣",
                Suit.Spades => "♠",
                _ => ""
            };
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: GetRankText
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Gauna rango tekstinį atvaizdavimą.
        /// </summary>
        /// <returns>
        /// Rango tekstas:
        /// - Ace = "A"
        /// - 2-10 = skaičius kaip tekstas
        /// - Jack = "J"
        /// - Queen = "Q"
        /// - King = "K"
        /// </returns>
        public string GetRankText()
        {
            return Rank switch
            {
                Rank.Ace => "A",
                Rank.Jack => "J",
                Rank.Queen => "Q",
                Rank.King => "K",
                _ => ((int)Rank).ToString(System.Globalization.CultureInfo.InvariantCulture)
            };
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: IsRed
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Tikrina ar korta yra raudonos spalvos.
        /// </summary>
        /// <returns>
        /// true - jei korta yra Hearts arba Diamonds
        /// false - jei korta yra Clubs arba Spades
        /// </returns>
        /// <remarks>
        /// Naudojama UI kortos piešimui - raudonos kortos piešiamos
        /// raudona spalva, juodos - juoda.
        /// </remarks>
        public bool IsRed()
        {
            return Suit == Suit.Hearts || Suit == Suit.Diamonds;
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: IsPairWith
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Tikrina ar ši korta sudaro porą su kita korta (split galimybei).
        /// </summary>
        /// <param name="other">Kita korta palyginimui</param>
        /// <returns>
        /// true - jei kortos gali būti splitinamos
        /// false - jei negali
        /// </returns>
        /// <remarks>
        /// SPLIT TAISYKLĖS:
        /// - Visos 10 vertės kortos (10, J, Q, K) gali būti splitinamos
        ///   tarpusavyje (pvz., K-Q, 10-J ir t.t.)
        /// - Kitos kortos - tik identiško rango (pvz., 8-8, A-A)
        /// </remarks>
        public bool IsPairWith(Card other)
        {
            if (other == null) return false;

            // 10 vertės kortos gali būti splitinamos tarpusavyje
            if (GetValue() == 10 && other.GetValue() == 10) return true;

            // Kitos kortos - tik vienodo rango
            return Rank == other.Rank;
        }

        // ───────────────────────────────────────────────────────────────────────
        // OVERRIDE: ToString
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Grąžina kortos tekstinį atvaizdavimą.
        /// </summary>
        /// <returns>
        /// Kortos tekstas (pvz., "A♥", "K♠", "10♦") arba "??" jei uždengta.
        /// </returns>
        public override string ToString()
        {
            return IsFaceDown ? "??" : $"{GetRankText()}{GetSuitSymbol()}";
        }
    }
}
