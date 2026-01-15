// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                            COLOR SCHEME                                   ║
// ║                     Žaidimo spalvų paletė                                 ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Šis failas saugo visas žaidime naudojamas spalvas vienoje vietoje.
//   Tai palengvina spalvų valdymą ir užtikrina nuoseklumą visame projekte.
//
// NAUDOJIMAS:
//   Importuokite: using static Blackjack.Constants.ColorScheme;
//   Arba naudokite: ColorScheme.TableGreen
//
// ═══════════════════════════════════════════════════════════════════════════════

using System.Drawing;

namespace Blackjack.Constants
{
    /// <summary>
    /// Žaidimo spalvų schema.
    /// Visos spalvos saugomos čia dėl lengvo valdymo ir nuoseklumo.
    /// </summary>
    public static class ColorScheme
    {
        // ───────────────────────────────────────────────────────────────────────
        // STALO SPALVOS (Žalia bazė)
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Pagrindinė stalo žalia spalva.
        /// Naudojama kaip pagrindinis fonas žaidimo metu.
        /// </summary>
        public static readonly Color TableGreen = Color.FromArgb(20, 85, 50);

        /// <summary>
        /// Tamsi žalia spalva.
        /// Naudojama viršutinėje panelėje ir šešėliams.
        /// </summary>
        public static readonly Color DarkGreen = Color.FromArgb(15, 55, 35);

        /// <summary>
        /// Vidutinė žalia spalva.
        /// Naudojama mygtukams ir akcentams.
        /// </summary>
        public static readonly Color MediumGreen = Color.FromArgb(25, 90, 55);

        // ───────────────────────────────────────────────────────────────────────
        // AKCENTŲ SPALVOS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Auksinė spalva.
        /// Naudojama antraštėms, rėmeliams ir svarbiam tekstui.
        /// </summary>
        public static readonly Color GoldColor = Color.FromArgb(255, 200, 50);

        /// <summary>
        /// Tamsi auksinė spalva.
        /// Naudojama gradient'ams ir šešėliams.
        /// </summary>
        public static readonly Color DarkGold = Color.FromArgb(200, 150, 30);

        // ───────────────────────────────────────────────────────────────────────
        // BŪSENŲ SPALVOS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Raudona spalva - neigiamoms būsenoms.
        /// Naudojama klaidoms, pralaimėjimams, STAND mygtukui.
        /// </summary>
        public static readonly Color RedColor = Color.FromArgb(180, 50, 50);

        /// <summary>
        /// Tamsi raudona spalva.
        /// Naudojama EXIT mygtukui ir kritinėms klaidoms.
        /// </summary>
        public static readonly Color DarkRed = Color.FromArgb(160, 30, 30);

        /// <summary>
        /// Žalia laimėjimo spalva.
        /// Naudojama laimėjimams ir patvirtinimo mygtukams.
        /// </summary>
        public static readonly Color WinGreen = Color.FromArgb(40, 160, 80);

        // ───────────────────────────────────────────────────────────────────────
        // PANELIŲ SPALVOS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Tamsus panelės fonas.
        /// Naudojamas popup langams (insurance, split, rules).
        /// </summary>
        public static readonly Color PanelDark = Color.FromArgb(30, 30, 30);

        /// <summary>
        /// Žetonų panelės spalva (ruda).
        /// </summary>
        public static readonly Color ChipPanelColor = Color.FromArgb(100, 50, 20);

        /// <summary>
        /// Action panelės spalva (tamsi ruda).
        /// </summary>
        public static readonly Color ActionPanelColor = Color.FromArgb(70, 35, 15);

        // ───────────────────────────────────────────────────────────────────────
        // MYGTUKŲ SPALVOS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// HIT mygtuko spalva (mėlyna).
        /// </summary>
        public static readonly Color HitButtonColor = Color.FromArgb(40, 120, 180);

        /// <summary>
        /// STAND mygtuko spalva (raudona).
        /// </summary>
        public static readonly Color StandButtonColor = Color.FromArgb(180, 50, 50);

        /// <summary>
        /// DOUBLE mygtuko spalva (violetinė).
        /// </summary>
        public static readonly Color DoubleButtonColor = Color.FromArgb(140, 80, 180);

        /// <summary>
        /// SPLIT mygtuko spalva (oranžinė).
        /// </summary>
        public static readonly Color SplitButtonColor = Color.FromArgb(220, 140, 40);

        /// <summary>
        /// CASH OUT mygtuko spalva (pilka).
        /// </summary>
        public static readonly Color CashOutButtonColor = Color.FromArgb(100, 100, 100);

        /// <summary>
        /// DEAL mygtuko spalva (žalia).
        /// </summary>
        public static readonly Color DealButtonColor = Color.FromArgb(40, 160, 80);

        /// <summary>
        /// NEW ROUND mygtuko spalva (auksinė).
        /// </summary>
        public static readonly Color NewRoundButtonColor = Color.FromArgb(200, 150, 50);

        // ───────────────────────────────────────────────────────────────────────
        // ŽETONŲ SPALVOS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// $5 žetono spalva (raudona).
        /// </summary>
        public static readonly Color Chip5Color = Color.FromArgb(200, 50, 50);

        /// <summary>
        /// $10 žetono spalva (mėlyna).
        /// </summary>
        public static readonly Color Chip10Color = Color.FromArgb(50, 100, 180);

        /// <summary>
        /// $20 žetono spalva (žalia).
        /// </summary>
        public static readonly Color Chip20Color = Color.FromArgb(50, 150, 80);

        /// <summary>
        /// $50 žetono spalva (oranžinė).
        /// </summary>
        public static readonly Color Chip50Color = Color.FromArgb(220, 140, 40);

        /// <summary>
        /// $100 žetono spalva (juoda).
        /// </summary>
        public static readonly Color Chip100Color = Color.FromArgb(30, 30, 30);

        // ───────────────────────────────────────────────────────────────────────
        // KORTŲ SPALVOS
        /// ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Raudonų kortų (♥♦) spalva.
        /// </summary>
        public static readonly Color CardRedColor = Color.FromArgb(200, 30, 30);

        /// <summary>
        /// Juodų kortų (♠♣) spalva.
        /// </summary>
        public static readonly Color CardBlackColor = Color.FromArgb(30, 30, 30);

        /// <summary>
        /// Kortos nugarėlės viršutinė gradient spalva.
        /// </summary>
        public static readonly Color CardBackTop = Color.FromArgb(60, 100, 180);

        /// <summary>
        /// Kortos nugarėlės apatinė gradient spalva.
        /// </summary>
        public static readonly Color CardBackBottom = Color.FromArgb(30, 60, 120);
    }
}
