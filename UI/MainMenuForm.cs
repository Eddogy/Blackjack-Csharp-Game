// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                         MAINMENUFORM.CS                                   ║
// ║                     Pagrindinio meniu langas                              ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Pradinis žaidimo langas su meniu mygtukais.
//   Leidžia pradėti žaidimą, peržiūrėti informaciją arba išeiti.
//
// FUNKCIJOS:
//   - PLAY mygtukas (atidaro GameForm)
//   - ABOUT mygtukas (rodo informaciją)
//   - EXIT mygtukas (uždaro programą)
//   - High DPI palaikymas
//
// NAVIGACIJA:
//   MainMenuForm → [PLAY] → GameForm → [MENU] → MainMenuForm
//
// ═══════════════════════════════════════════════════════════════════════════════

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Blackjack.Controls;

namespace Blackjack.UI
{
    // ═══════════════════════════════════════════════════════════════════════════
    // KLASĖ: MAINMENUFORM
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Pagrindinio meniu forma su Vegas kazino stiliaus dizainu.
    /// </summary>
    /// <remarks>
    /// LANGO DYDIS: 650x550 (prieš scaling)
    /// 
    /// HIGH DPI:
    /// Langas automatiškai pritaiko dydžius pagal ekrano DPI.
    /// Scale koeficientas = DeviceDpi / 96.
    /// </remarks>
    public class MainMenuForm : Form
    {
        // ───────────────────────────────────────────────────────────────────────
        // UI KOMPONENTAI
        // ───────────────────────────────────────────────────────────────────────

        private GradientButton btnPlay = null!;
        private GradientButton btnAbout = null!;
        private GradientButton btnExit = null!;
        private Panel aboutPanel = null!;

        // ───────────────────────────────────────────────────────────────────────
        // SPALVOS
        // ───────────────────────────────────────────────────────────────────────

        private static readonly Color DarkGreen = Color.FromArgb(15, 65, 40);
        private static readonly Color MediumGreen = Color.FromArgb(25, 90, 55);
        private static readonly Color GoldColor = Color.FromArgb(255, 200, 50);
        private static readonly Color DarkGold = Color.FromArgb(200, 150, 30);
        private static readonly Color DarkRed = Color.FromArgb(160, 30, 30);

        // ───────────────────────────────────────────────────────────────────────
        // DPI MASTELIS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// DPI mastelio koeficientas.
        /// 1.0 = 96 DPI (100%), 1.5 = 144 DPI (150%), etc.
        /// </summary>
        private readonly float scale;

        // ───────────────────────────────────────────────────────────────────────
        // KONSTRUKTORIUS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria naują pagrindinio meniu langą.
        /// </summary>
        public MainMenuForm()
        {
            // ───────────────────────────────────────────────────────────────────
            // PIEŠIMO KOKYBĖ
            // ───────────────────────────────────────────────────────────────────
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.UserPaint |
                         ControlStyles.DoubleBuffer |
                         ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.ResizeRedraw, true);
            this.UpdateStyles();

            // ───────────────────────────────────────────────────────────────────
            // DPI MASTELIO SKAIČIAVIMAS
            // ───────────────────────────────────────────────────────────────────
            this.scale = this.DeviceDpi / 96f;

            InitializeComponents();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: InitializeComponents
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Inicializuoja visus UI komponentus.
        /// </summary>
        private void InitializeComponents()
        {
            // ───────────────────────────────────────────────────────────────────
            // FORMOS NUSTATYMAI
            // ───────────────────────────────────────────────────────────────────
            int formW = (int)(650 * scale);
            int formH = (int)(550 * scale);

            this.Text = "♠Blackjack♠";
            this.ClientSize = new Size(formW, formH);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = DarkGreen;
            this.Paint += MainMenuForm_Paint;

            // ───────────────────────────────────────────────────────────────────
            // PAVADINIMAS (TITLE)
            // ───────────────────────────────────────────────────────────────────
            float titleFontSize = 52f;

            // Šešėlis
            Label titleShadow = new()
            {
                Text = "♠BLACKJACK♠",
                Font = new Font("Georgia", titleFontSize, FontStyle.Bold | FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 0, 0, 0),
                AutoSize = true
            };
            this.Controls.Add(titleShadow);
            titleShadow.Location = new Point((int)((formW - titleShadow.PreferredWidth) / 2) + (int)(4 * scale), (int)(64 * scale));

            // Pagrindinis tekstas
            Label titleLabel = new()
            {
                Text = "♠BLACKJACK♠",
                Font = new Font("Georgia", titleFontSize, FontStyle.Bold | FontStyle.Italic),
                ForeColor = GoldColor,
                AutoSize = true,
                BackColor = Color.Transparent
            };
            this.Controls.Add(titleLabel);
            titleLabel.Location = new Point((int)((formW - titleLabel.PreferredWidth) / 2), (int)(60 * scale));
            titleLabel.BringToFront();

            // ───────────────────────────────────────────────────────────────────
            // MYGTUKAI
            // ───────────────────────────────────────────────────────────────────
            int btnW = (int)(240 * scale);
            int btnH = (int)(60 * scale);
            int startY = (int)(200 * scale);
            int gapY = (int)(80 * scale);
            int btnX = (formW - btnW) / 2;

            // PLAY
            btnPlay = new GradientButton(GoldColor, DarkGold, scale)
            {
                Text = "♣  PLAY  ♣",
                Location = new Point(btnX, startY),
                Size = new Size(btnW, btnH)
            };
            btnPlay.Click += BtnPlay_Click;
            this.Controls.Add(btnPlay);

            // ABOUT
            btnAbout = new GradientButton(MediumGreen, DarkGreen, scale)
            {
                Text = "♦  ABOUT  ♦",
                Location = new(btnX, startY + gapY),
                Size = new Size(btnW, btnH)
            };
            btnAbout.Click += BtnAbout_Click;
            this.Controls.Add(btnAbout);

            // EXIT
            btnExit = new GradientButton(DarkRed, Color.FromArgb(100, 20, 20), scale)
            {
                Text = "♥  EXIT  ♥",
                Location = new(btnX, startY + gapY * 2),
                Size = new Size(btnW, btnH)
            };
            btnExit.Click += BtnExit_Click;
            this.Controls.Add(btnExit);

            // ───────────────────────────────────────────────────────────────────
            // COPYRIGHT
            // ───────────────────────────────────────────────────────────────────
            Label copyrightLabel = new()
            {
                Text = "© 2025 Edgaras Mitkus",
                Font = new Font("Georgia", 10, FontStyle.Italic),
                ForeColor = Color.FromArgb(140, 140, 140),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            this.Controls.Add(copyrightLabel);
            copyrightLabel.Location = new Point((formW - copyrightLabel.PreferredWidth) / 2, (int)(470 * scale));

            // ───────────────────────────────────────────────────────────────────
            // ABOUT PANELIS
            // ───────────────────────────────────────────────────────────────────
            CreateAboutPanel();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: CreateAboutPanel
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria About popup panelį.
        /// </summary>
        private void CreateAboutPanel()
        {
            int panelW = (int)(520 * scale);
            int panelH = (int)(280 * scale);

            aboutPanel = new Panel
            {
                Size = new Size(panelW, panelH),
                BackColor = Color.FromArgb(25, 25, 25),
                Visible = false,
                Left = (this.ClientSize.Width - panelW) / 2,
                Top = (int)(130 * scale)
            };

            aboutPanel.Paint += (s, e) =>
            {
                DrawRoundedPanel(e.Graphics, aboutPanel, (int)(15 * scale), Color.FromArgb(80, GoldColor));
            };

            // Titulas
            Label titleLbl = new()
            {
                Text = "━━━ ABOUT ━━━",
                Font = new Font("Georgia", 20, FontStyle.Bold | FontStyle.Italic),
                ForeColor = GoldColor,
                AutoSize = true,
                BackColor = Color.Transparent
            };
            aboutPanel.Controls.Add(titleLbl);
            titleLbl.Location = new Point((panelW - titleLbl.PreferredWidth) / 2, (int)(25 * scale));

            // Informacija
            Label infoLbl = new()
            {
                Text = "♠  Project: Blackjack  ♠\n\n♦  Author: Edgaras Mitkus  ♦\n\n♣  Version: 1.0  ♣",
                Font = new Font("Georgia", 14, FontStyle.Italic),
                ForeColor = Color.White,
                Location = new Point((int)(50 * scale), (int)(80 * scale)),
                Size = new Size(panelW - (int)(100 * scale), (int)(120 * scale)),
                TextAlign = ContentAlignment.TopCenter,
                BackColor = Color.Transparent
            };
            aboutPanel.Controls.Add(infoLbl);

            // Uždarymo mygtukas
            int closeBtnW = (int)(180 * scale);
            int closeBtnH = (int)(50 * scale);

            GradientButton btnClose = new(MediumGreen, DarkGreen, scale)
            {
                Text = "CLOSE",
                Size = new Size(closeBtnW, closeBtnH),
                Location = new Point((panelW - closeBtnW) / 2, (int)(210 * scale))
            };
            btnClose.Click += (s, e) => { aboutPanel.Visible = false; };
            aboutPanel.Controls.Add(btnClose);

            this.Controls.Add(aboutPanel);
            aboutPanel.BringToFront();
        }

        // ───────────────────────────────────────────────────────────────────────
        // PAINT METODAI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Piešia formos foną su gradient.
        /// </summary>
        private void MainMenuForm_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            using LinearGradientBrush brush = new(
                this.ClientRectangle,
                Color.FromArgb(20, 80, 50),
                Color.FromArgb(10, 50, 30),
                LinearGradientMode.Vertical);
            e.Graphics.FillRectangle(brush, this.ClientRectangle);
        }

        /// <summary>
        /// Piešia suapvalintą panelę su rėmeliu.
        /// </summary>
        private static void DrawRoundedPanel(Graphics g, Panel panel, int radius, Color borderColor)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using GraphicsPath path = GetRoundedRectPath(new Rectangle(0, 0, panel.Width - 1, panel.Height - 1), radius);
            using SolidBrush brush = new(panel.BackColor);
            using Pen pen = new(borderColor, 2);
            g.FillPath(brush, path);
            g.DrawPath(pen, path);
        }

        /// <summary>
        /// Sukuria suapvalinto stačiakampio kelią.
        /// </summary>
        private static GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ───────────────────────────────────────────────────────────────────────
        // MYGTUKŲ EVENTAI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// PLAY mygtuko paspaudimas - atidaro žaidimo langą.
        /// </summary>
        private void BtnPlay_Click(object? sender, EventArgs e)
        {
            var gameForm = new GameForm();
            gameForm.FormClosed += (s, args) => this.Show();
            this.Hide();
            gameForm.Show();
        }

        /// <summary>
        /// ABOUT mygtuko paspaudimas - rodo informacijos panelį.
        /// </summary>
        private void BtnAbout_Click(object? sender, EventArgs e)
        {
            aboutPanel.Visible = true;
            aboutPanel.BringToFront();
        }

        /// <summary>
        /// EXIT mygtuko paspaudimas - uždaro programą.
        /// </summary>
        private void BtnExit_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
