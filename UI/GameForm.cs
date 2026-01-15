// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                           GAMEFORM.CS                                     ║
// ║                     Pagrindinis žaidimo langas                            ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Pagrindinis žaidimo langas. Tai yra partial klasė, padalinta į kelis failus
//   geresniam kodo organizavimui.
//
// PARTIAL FAILAI:
//   - GameForm.cs (šis failas) - laukai, savybės, konstruktorius
//   - GameForm.UI.cs - UI komponentų inicializacija
//   - GameForm.Logic.cs - žaidimo logikos event handlers
//   - GameForm.Animation.cs - animacijos ir piešimo metodai
//
// LANGO DYDIS: 1600x900 (fullscreen)
//
// ═══════════════════════════════════════════════════════════════════════════════

using System.Drawing;
using System.Windows.Forms;
using Blackjack.Constants;
using Blackjack.Controls;
using Blackjack.Core;

namespace Blackjack.UI
{
    // ═══════════════════════════════════════════════════════════════════════════
    // PARTIAL KLASĖ: GAMEFORM - LAUKAI IR KONSTRUKTORIUS
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Pagrindinis žaidimo langas - valdo visą UI ir žaidimo logiką.
    /// </summary>
    /// <remarks>
    /// ARCHITEKTŪRA:
    /// GameForm koordinuoja tarp GameController (logika) ir UI (vizualizacija).
    /// 
    /// ATSAKOMYBĖS:
    /// - UI komponentų valdymas
    /// - Animacijų vykdymas
    /// - Vartotojo įvesties apdorojimas
    /// - Žaidimo būsenos atvaizdavimas
    /// </remarks>
    public partial class GameForm : Form
    {
        // ───────────────────────────────────────────────────────────────────────
        // ŽAIDIMO VALDIKLIS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Pagrindinis žaidimo logikos valdiklis.
        /// </summary>
        private readonly GameController game;

        // ───────────────────────────────────────────────────────────────────────
        // BŪSENOS KINTAMIEJI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Laukiantis statymas (prieš paspaudžiant DEAL).
        /// </summary>
        private decimal pendingBet = 0;

        /// <summary>
        /// Ar šiuo metu vyksta animacija.
        /// Blokuoja vartotojo veiksmus animacijos metu.
        /// </summary>
        /// <remarks>
        /// Kai isAnimating = true, visi mygtukų paspaudimai ignoruojami.
        /// Tai užtikrina, kad žaidėjas negali spaudinėti mygtukų
        /// kol vyksta kortų dalinimo ar kitos animacijos.
        /// </remarks>
        private bool isAnimating;

        /// <summary>
        /// Kadrų skaitliukas (debug tikslams).
        /// </summary>
        /// <remarks>
        /// Skaičiuoja kiek kartų OnPaint metodas buvo iškviestas per sekundę.
        /// Naudojamas FPS (frames per second) rodymui title bar'e.
        /// Kiekvieną sekundę statTimer nustato šį skaitiklį į 0.
        /// </remarks>
        private int frameCount;

        /// <summary>
        /// FPS ir RAM matuoklio timer.
        /// </summary>
        private readonly System.Windows.Forms.Timer statTimer;

        // ───────────────────────────────────────────────────────────────────────
        // SPALVOS (IŠ COLORSCHEME)
        // ───────────────────────────────────────────────────────────────────────

        private static readonly Color TableGreen = ColorScheme.TableGreen;
        private static readonly Color DarkGreen = ColorScheme.DarkGreen;
        private static readonly Color GoldColor = ColorScheme.GoldColor;
        private static readonly Color RedColor = ColorScheme.RedColor;
        private static readonly Color WinGreen = ColorScheme.WinGreen;
        private static readonly Color PanelDark = ColorScheme.PanelDark;

        // ───────────────────────────────────────────────────────────────────────
        // UI KOMPONENTAI: PANELĖS
        // ───────────────────────────────────────────────────────────────────────

        private Panel topPanel = null!;
        private Panel dealerPanel = null!;
        private Panel playerPanel = null!;
        private Panel splitPanel = null!;
        private Panel chipPanel = null!;
        private Panel actionPanel = null!;

        // ───────────────────────────────────────────────────────────────────────
        // UI KOMPONENTAI: POPUP PANELĖS
        // ───────────────────────────────────────────────────────────────────────

        private Panel insurancePanel = null!;
        private Panel splitConfirmPanel = null!;
        private Panel cuttingCardPanel = null!;
        private Panel rulesPanel = null!;
        private Panel redCardPanel = null!;

        // ───────────────────────────────────────────────────────────────────────
        // UI KOMPONENTAI: LABELS
        // ───────────────────────────────────────────────────────────────────────

        private Label lblBalance = null!;
        private Label lblMessage = null!;
        private Label lblErrorMsg = null!;
        private Label lblDealerTitle = null!;
        private Label lblDealerValue = null!;
        private Label lblPlayerTitle = null!;
        private Label lblPlayerValue = null!;
        private Label lblSplitTitle = null!;
        private Label lblSplitValue = null!;
        private Label lblShoeTitle = null!;
        private Label lblCardsTitle = null!;
        private Label lblInsuranceInfo = null!;
        private Label lblSplitInfo = null!;

        // ───────────────────────────────────────────────────────────────────────
        // UI KOMPONENTAI: MYGTUKAI
        // ───────────────────────────────────────────────────────────────────────

        private VegasMenuButton btnMenu = null!;
        private VegasMenuButton btnRules = null!;
        private VegasMenuButton btnDeal = null!;
        private VegasMenuButton btnHit = null!;
        private VegasMenuButton btnStand = null!;
        private VegasMenuButton btnDouble = null!;
        private VegasMenuButton btnSplit = null!;
        private VegasMenuButton btnCashOut = null!;
        private VegasMenuButton btnNewRound = null!;
        private VegasMenuButton btnClearBet = null!;
        private VegasMenuButton btnInsYes = null!;
        private VegasMenuButton btnInsNo = null!;
        private VegasMenuButton btnSplitYes = null!;
        private VegasMenuButton btnSplitNo = null!;
        private VegasMenuButton btnCuttingCardOk = null!;

        // ───────────────────────────────────────────────────────────────────────
        // UI KOMPONENTAI: ŽETONAI IR SHOE
        // ───────────────────────────────────────────────────────────────────────

        private readonly List<ChipButton> chipButtons = [];
        private ShoePanel shoePanel = null!;

        // ───────────────────────────────────────────────────────────────────────
        // UI KOMPONENTAI: KORTŲ SKAIČIUOKLIS
        // ───────────────────────────────────────────────────────────────────────

        private readonly Dictionary<Rank, Label> cardCountLabels = [];

        // ───────────────────────────────────────────────────────────────────────
        // KONSTRUKTORIUS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria naują žaidimo langą.
        /// </summary>
        public GameForm()
        {
            // ───────────────────────────────────────────────────────────────────
            // ŽAIDIMO VALDIKLIO INICIALIZACIJA
            // ───────────────────────────────────────────────────────────────────
            game = new GameController();

            // ───────────────────────────────────────────────────────────────────
            // FORMOS NUSTATYMAI
            // ───────────────────────────────────────────────────────────────────
            this.Text = "♠ Blackjack ♠";
            this.ClientSize = new Size(1382, 885);
            this.WindowState = FormWindowState.Maximized;
            // FormBorderStyle default = Sizable (su rėmais ir Windows mygtukais)
            this.BackColor = TableGreen;
            this.DoubleBuffered = true;
            this.KeyPreview = true;

            // ───────────────────────────────────────────────────────────────────
            // PIEŠIMO KOKYBĖ
            // ───────────────────────────────────────────────────────────────────
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.UserPaint |
                         ControlStyles.DoubleBuffer |
                         ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.ResizeRedraw, true);

            // ───────────────────────────────────────────────────────────────────
            // UI INICIALIZACIJA
            // ───────────────────────────────────────────────────────────────────
            InitializeUI();

            // ───────────────────────────────────────────────────────────────────
            // EVENT HANDLERS
            // ───────────────────────────────────────────────────────────────────
            this.Paint += GameForm_Paint;
            this.Resize += (s, e) => 
            { 
                RepositionControls(); 
                if (!isAnimating) UpdateUI();
            };

            // ───────────────────────────────────────────────────────────────────
            // FPS IR RAM MATUOKLIS
            // ───────────────────────────────────────────────────────────────────
            statTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            statTimer.Tick += (s, e) =>
            {
                long memoryUsed = System.Diagnostics.Process.GetCurrentProcess().WorkingSet64 / 1024 / 1024;
                this.Text = $"♠ Blackjack ♠ [ {this.ClientSize.Width} x {this.ClientSize.Height} ] | FPS: {frameCount} | RAM: {memoryUsed} MB";
                frameCount = 0;
            };
            statTimer.Start();

            // ───────────────────────────────────────────────────────────────────
            // PRADINĖ BŪSENA
            // ───────────────────────────────────────────────────────────────────
            UpdateShoeDisplay();
            UpdateCardCountDisplay();
            UpdateUI();
        }
    }
}
