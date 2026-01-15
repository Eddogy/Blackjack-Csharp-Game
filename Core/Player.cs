// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                             PLAYER.CS                                     ║
// ║                     Žaidėjo klasė                                         ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Ši klasė reprezentuoja žaidėją blackjack žaidime.
//   Valdo žaidėjo balansą, statymus, rankas ir split funkcionalumą.
//
// PAGRINDINĖS FUNKCIJOS:
//   - Balanso valdymas (Balance)
//   - Statymų dėjimas (PlaceBet)
//   - Split rankų valdymas (Split, GetActiveHand)
//   - Rankų išvalymas naujam raundui (ClearHands)
//
// SUSIJĘ FAILAI:
//   - Hand.cs (žaidėjas turi vieną arba dvi rankas)
//   - GameController.cs (valdo žaidėją)
//   - Constants/GameSettings.cs (pradinis balansas)
//
// ═══════════════════════════════════════════════════════════════════════════════

using Blackjack.Constants;

namespace Blackjack.Core
{
    // ═══════════════════════════════════════════════════════════════════════════
    // KLASĖ: PLAYER (ŽAIDĖJAS)
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Žaidėjo klasė su balanso valdymu, statymais ir split funkcionalumu.
    /// </summary>
    /// <remarks>
    /// SPLIT LOGIKA:
    /// Kai žaidėjas splitina porą:
    /// 1. Sukuriama SplitHand su antra korta
    /// 2. Antra korta pašalinama iš pagrindinės Hand
    /// 3. Nurašomas papildomas statymas
    /// 4. Žaidžiama pirma pagrindinė ranka (ActiveHandIndex = 0)
    /// 5. Tada žaidžiama split ranka (ActiveHandIndex = 1)
    /// 
    /// CASH OUT BŪSENOS:
    /// MainHandCashedOut ir SplitHandCashedOut seka, kurios rankos
    /// buvo pasiduotos (cash out). Tai svarbu nustatant laimėtoją.
    /// </remarks>
    /// <param name="startingBalance">Pradinis balansas (numatyta: $100)</param>
    public class Player(decimal startingBalance = GameSettings.STARTING_BALANCE)
    {
        // ───────────────────────────────────────────────────────────────────────
        // SAVYBĖS: RANKOS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Pagrindinė žaidėjo ranka.
        /// Visada egzistuoja, net kai split.
        /// </summary>
        public Hand Hand { get; private set; } = new Hand();

        /// <summary>
        /// Split ranka.
        /// null jei žaidėjas nesplitino.
        /// </summary>
        public Hand? SplitHand { get; private set; }

        // ───────────────────────────────────────────────────────────────────────
        // SAVYBĖS: BALANSAS IR STATYMAI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Žaidėjo pinigų balansas.
        /// Mažėja kai statoma, didėja kai laimima.
        /// </summary>
        public decimal Balance { get; set; } = startingBalance;

        /// <summary>
        /// Dabartinis statymas vienai rankai.
        /// Jei split - abu statymai yra CurrentBet dydžio.
        /// </summary>
        public decimal CurrentBet { get; set; } = 0;

        // ───────────────────────────────────────────────────────────────────────
        // SAVYBĖS: SPLIT BŪSENA
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Ar žaidėjas splitino ranką šiame raunde.
        /// </summary>
        public bool HasSplit { get; private set; } = false;

        /// <summary>
        /// Aktyvios rankos indeksas.
        /// 0 = pagrindinė ranka (Hand)
        /// 1 = split ranka (SplitHand)
        /// </summary>
        public int ActiveHandIndex { get; set; } = 0;

        /// <summary>
        /// Ar pagrindinė ranka buvo cashed out.
        /// Jei true - ši ranka nedalyvauja laimėtojo nustatyme.
        /// </summary>
        public bool MainHandCashedOut { get; set; } = false;

        /// <summary>
        /// Ar split ranka buvo cashed out.
        /// Jei true - ši ranka nedalyvauja laimėtojo nustatyme.
        /// </summary>
        public bool SplitHandCashedOut { get; set; } = false;

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: PlaceBet
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Padeda statymą - nurašo pinigus iš balanso.
        /// </summary>
        /// <param name="amount">Statymo suma</param>
        /// <exception cref="InvalidOperationException">Jei nepakanka pinigų</exception>
        /// <remarks>
        /// VEIKSMAI:
        /// 1. Tikrina ar pakanka balanso
        /// 2. Nustato CurrentBet
        /// 3. Atima sumą iš Balance
        /// 
        /// SVARBU: Statymas nurašomas iš balanso iškart, ne raundo pabaigoje.
        /// </remarks>
        public void PlaceBet(decimal amount)
        {
            if (amount > Balance)
                throw new InvalidOperationException("Insufficient balance");

            CurrentBet = amount;
            Balance -= amount;
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: Split
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Splitina ranką į dvi atskiras rankas.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Jei negalima splitinti (ne pora arba nepakanka pinigų)
        /// </exception>
        /// <remarks>
        /// SĄLYGOS:
        /// - Ranka turi būti pora (Hand.CanSplit() = true)
        /// - Pakankamas balansas antram statymui (CurrentBet <= Balance)
        /// 
        /// VEIKSMAI:
        /// 1. Sukuriama nauja SplitHand
        /// 2. Antra korta perkeliama iš Hand į SplitHand
        /// 3. Nurašomas papildomas statymas
        /// 4. HasSplit = true
        /// 5. ActiveHandIndex = 0 (pradedame nuo pagrindinės)
        /// 
        /// SPLIT TAISYKLĖS:
        /// - Kiekviena ranka žaidžiama atskirai
        /// - Kiekviena ranka turi savo statymą (abu = CurrentBet)
        /// - Negalima re-split (splitinti split ranką)
        /// </remarks>
        public void Split()
        {
            // Tikrinti ar galima splitinti
            if (!Hand.CanSplit())
                throw new InvalidOperationException("Cannot split");

            if (CurrentBet > Balance)
                throw new InvalidOperationException("Insufficient balance for split");

            // ───────────────────────────────────────────────────────────────────
            // ŽINGSNIS 1: Sukurti split ranką su antra korta
            // ───────────────────────────────────────────────────────────────────
            SplitHand = new Hand();
            SplitHand.AddCard(Hand.Cards[1]);

            // ───────────────────────────────────────────────────────────────────
            // ŽINGSNIS 2: Pašalinti antrą kortą iš pagrindinės rankos
            // ───────────────────────────────────────────────────────────────────
            Hand.RemoveAt(1);

            // ───────────────────────────────────────────────────────────────────
            // ŽINGSNIS 3: Nurašyti statymą už split ranką
            // ───────────────────────────────────────────────────────────────────
            Balance -= CurrentBet;

            // ───────────────────────────────────────────────────────────────────
            // ŽINGSNIS 4: Nustatyti split būseną
            // ───────────────────────────────────────────────────────────────────
            HasSplit = true;
            ActiveHandIndex = 0;  // Pradedame nuo pagrindinės rankos
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: ClearHands
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Išvalo visas rankas ir atstato split būseną naujam raundui.
        /// </summary>
        /// <remarks>
        /// Kviečiama kiekvieno naujo raundo pradžioje.
        /// Atstato visas rankų susijusias būsenas į pradinę.
        /// </remarks>
        public void ClearHands()
        {
            Hand.Clear();
            SplitHand = null;
            HasSplit = false;
            ActiveHandIndex = 0;
            MainHandCashedOut = false;
            SplitHandCashedOut = false;
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: GetActiveHand
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Grąžina šiuo metu aktyvią ranką.
        /// </summary>
        /// <returns>
        /// Pagrindinė ranka (Hand) jei ActiveHandIndex = 0
        /// Split ranka (SplitHand) jei ActiveHandIndex = 1 ir HasSplit
        /// </returns>
        /// <remarks>
        /// Naudojama nustatyti, kuriai rankai taikyti veiksmus
        /// (hit, stand, double, cash out).
        /// </remarks>
        public Hand GetActiveHand()
        {
            if (HasSplit && ActiveHandIndex == 1 && SplitHand != null)
                return SplitHand;
            return Hand;
        }
    }
}
