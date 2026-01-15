// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                           GAME SETTINGS                                   ║
// ║                     Žaidimo konfigūracijos konstantos                     ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Šis failas saugo visas pagrindines žaidimo konstantas vienoje vietoje.
//   Čia galima lengvai keisti žaidimo parametrus be poreikio ieškoti po
//   kitus failus.
//
// NAUDOJIMAS:
//   Importuokite: using static Blackjack.Constants.GameSettings;
//   Arba naudokite: GameSettings.DECK_COUNT
//
// ═══════════════════════════════════════════════════════════════════════════════

#pragma warning disable CA1707 // Identifiers should not contain underscores

namespace Blackjack.Constants
{
    /// <summary>
    /// Žaidimo nustatymų konstantos.
    /// Visi pagrindiniai žaidimo parametrai saugomi čia.
    /// </summary>
    public static class GameSettings
    {
        // ───────────────────────────────────────────────────────────────────────
        // KALADĖS NUSTATYMAI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Kaladžių skaičius bate (shoe).
        /// Standartinis Blackjack naudoja 6 kalades (312 kortų).
        /// </summary>
        public const int DECK_COUNT = 6;

        /// <summary>
        /// Bendras kortų skaičius bate.
        /// Apskaičiuojama: 6 kaladės × 52 kortos = 312.
        /// </summary>
        public const int TOTAL_CARDS = DECK_COUNT * 52;

        // ───────────────────────────────────────────────────────────────────────
        // PENETRATION (CUTTING CARD POZICIJA)
        // ───────────────────────────────────────────────────────────────────────
        // 
        // SVARBU: Šis parametras nustato, kiek kortų bus panaudota prieš
        // maišant kaladę iš naujo.
        //
        // REIKŠMĖS:
        //   0.15 = 15% (greitam testavimui - maišoma labai dažnai)
        //   0.50 = 50% (vidutinis)
        //   0.75 = 75% (standartinis kazino)
        //   0.85 = 85% (gilus penetration)
        //
        // TESTAVIMUI: Naudokite 0.15 kad greitai pamatytumėte cutting card
        // PRODUKCIJAI: Naudokite 0.75 arba daugiau
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Cutting card pozicija (procentais nuo bato viršaus).
        /// Žemesnė reikšmė = dažnesnis maišymas (greitas testavimas).
        /// Aukštesnė reikšmė = retesnis maišymas (realistiškesnis žaidimas).
        /// </summary>
        public const double PENETRATION = 0.15;

        // ───────────────────────────────────────────────────────────────────────
        // BALANSO NUSTATYMAI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Pradinis žaidėjo balansas doleriais.
        /// </summary>
        public const decimal STARTING_BALANCE = 100m;

        /// <summary>
        /// Minimalus statymas doleriais.
        /// Žaidimas baigiasi kai balansas mažesnis už šią sumą.
        /// </summary>
        public const decimal MINIMUM_BET = 5m;

        // ───────────────────────────────────────────────────────────────────────
        // IŠMOKŲ NUSTATYMAI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Blackjack išmokos koeficientas.
        /// 2.5 reiškia 3:2 išmoką (statymas × 2.5 = statymas + laimėjimas).
        /// Pavyzdys: $10 statymas → $25 grąžinama ($10 + $15 laimėjimas).
        /// </summary>
        public const decimal BLACKJACK_PAYOUT = 2.5m;

        /// <summary>
        /// Insurance išmokos koeficientas.
        /// 3.0 reiškia 2:1 išmoką (insurance × 3 = insurance + laimėjimas).
        /// Pavyzdys: $5 insurance → $15 grąžinama ($5 + $10 laimėjimas).
        /// </summary>
        public const decimal INSURANCE_PAYOUT = 3m;

        /// <summary>
        /// Cash out grąžinimo koeficientas.
        /// 0.5 reiškia 50% statymo grąžinama.
        /// </summary>
        public const decimal CASHOUT_RETURN = 0.5m;

        // ───────────────────────────────────────────────────────────────────────
        // DALINTOJO TAISYKLĖS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Vertė, ties kuria dalintojas privalo sustoti (stand).
        /// Standartas: 17 ir daugiau - dalintojas stovi.
        /// </summary>
        public const int DEALER_STAND_VALUE = 17;

        // ───────────────────────────────────────────────────────────────────────
        // ŽETONŲ NOMINALAI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Galimi žetonų nominalai statymams.
        /// </summary>
        public static readonly int[] CHIP_VALUES = [5, 10, 20, 50, 100];
    }
}

#pragma warning restore CA1707
