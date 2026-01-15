// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                             DEALER.CS                                     ║
// ║                     Dalintojo klasė                                       ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Ši klasė reprezentuoja dalintoją (dealer) blackjack žaidime.
//   Dalintojas veikia pagal griežtas kazino taisykles - neturi
//   jokio pasirinkimo laisvės.
//
// DALINTOJO TAISYKLĖS:
//   - PRIVALO imti kortą (hit) jei rankos vertė < 17
//   - PRIVALO sustoti (stand) jei rankos vertė >= 17
//   - Tai taikoma ir soft 17 (A+6) - dalintojas stovi
//
// SUSIJĘ FAILAI:
//   - Hand.cs (dalintojas turi vieną ranką)
//   - GameController.cs (valdo dalintoją)
//   - Constants/GameSettings.cs (DEALER_STAND_VALUE)
//
// ═══════════════════════════════════════════════════════════════════════════════

using Blackjack.Constants;

namespace Blackjack.Core
{
    // ═══════════════════════════════════════════════════════════════════════════
    // KLASĖ: DEALER (DALINTOJAS)
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Dalintojo klasė su AI logika pagal kazino taisykles.
    /// </summary>
    /// <remarks>
    /// DALINTOJO AI:
    /// Dalintojas neturi jokio sprendimų priėmimo - jis tiesiog
    /// seka griežtas taisykles:
    /// 
    /// - Jei rankos vertė &lt; 17 → PRIVALO imti kortą
    /// - Jei rankos vertė >= 17 → PRIVALO sustoti
    /// 
    /// HOLE CARD:
    /// Dalintojo antra korta (hole card) pradžioje yra uždengta.
    /// Ji atskleidžiama tik po žaidėjo ėjimų arba jei tikrinamas
    /// dalintojo blackjack.
    /// 
    /// INSURANCE:
    /// Kai dalintojo atvira korta yra Ace, žaidėjui siūlomas
    /// insurance statymas prieš dalintojo blackjack.
    /// </remarks>
    public class Dealer
    {
        // ───────────────────────────────────────────────────────────────────────
        // SAVYBĖS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Dalintojo ranka.
        /// </summary>
        public Hand Hand { get; private set; }

        // ───────────────────────────────────────────────────────────────────────
        // KONSTRUKTORIUS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria naują dalintoją su tuščia ranka.
        /// </summary>
        public Dealer()
        {
            Hand = new Hand();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: ShouldDraw
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Tikrina ar dalintojas turi imti dar vieną kortą.
        /// </summary>
        /// <returns>true jei reikia imti kortą, false jei sustoti</returns>
        /// <remarks>
        /// TAISYKLĖ:
        /// Hit on 16 or less, stand on 17 or more.
        /// 
        /// Dalintojas neturi pasirinkimo - ši taisyklė yra privaloma.
        /// Soft 17 (A+6) irgi laikoma 17, todėl dalintojas stovi.
        /// </remarks>
        public bool ShouldDraw()
        {
            return Hand.GetValue() < GameSettings.DEALER_STAND_VALUE;
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: GetUpCard
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Grąžina dalintojo atvirą kortą (pirmą kortą).
        /// </summary>
        /// <returns>Atvira korta (up card)</returns>
        /// <exception cref="InvalidOperationException">Jei dalintojas neturi kortų</exception>
        /// <remarks>
        /// Up card - tai korta, kurią žaidėjas mato nuo pat pradžių.
        /// Ji naudojama žaidėjo sprendimams priimti ir insurance
        /// pasiūlymui (jei Ace).
        /// </remarks>
        public Card GetUpCard()
        {
            if (Hand.Cards.Count > 0)
                return Hand.Cards[0];
            throw new InvalidOperationException("Dealer has no cards");
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: HasAceUpCard
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Tikrina ar dalintojo atvira korta yra tūzas.
        /// </summary>
        /// <returns>true jei atvira korta yra Ace</returns>
        /// <remarks>
        /// Kai dalintojo up card yra Ace:
        /// 1. Žaidėjui siūlomas insurance statymas
        /// 2. Insurance kainuoja pusę pradinio statymo
        /// 3. Insurance moka 2:1 jei dalintojas turi blackjack
        /// </remarks>
        public bool HasAceUpCard()
        {
            return Hand.Cards.Count > 0 && Hand.Cards[0].Rank == Rank.Ace;
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: RevealHoleCard
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Atskleidžia dalintojo paslėptą kortą (hole card).
        /// </summary>
        /// <remarks>
        /// Hole card atskleidžiama:
        /// - Po žaidėjo visų ėjimų (stand, bust, blackjack)
        /// - Kai tikrinamas dalintojo blackjack
        /// - Kai žaidėjas pasirinka cash out
        /// 
        /// Metodas pakeičia antros kortos IsFaceDown į false.
        /// </remarks>
        public void RevealHoleCard()
        {
            if (Hand.Cards.Count > 1)
                Hand.Cards[1].IsFaceDown = false;
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: ClearHand
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Išvalo dalintojo ranką naujam raundui.
        /// </summary>
        /// <remarks>
        /// Kviečiama kiekvieno naujo raundo pradžioje.
        /// </remarks>
        public void ClearHand()
        {
            Hand.Clear();
        }
    }
}
