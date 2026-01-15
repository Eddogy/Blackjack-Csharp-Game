// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                         GRADIENTBUTTON.CS                                 ║
// ║                     Gradient mygtuko kontrolė                             ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Custom Button kontrolė su gradient fonu.
//   Naudojama pagrindiniame meniu (MainMenuForm).
//
// FUNKCIJOS:
//   - Vertikalus gradient fonas
//   - Suapvalinti kampai
//   - Hover efektas
//   - High DPI palaikymas (scale parametras)
//
// NAUDOJIMAS:
//   var btn = new GradientButton(Color.Gold, Color.DarkGoldenrod, 1.5f);
//
// ═══════════════════════════════════════════════════════════════════════════════

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Blackjack.Controls
{
    // ═══════════════════════════════════════════════════════════════════════════
    // KLASĖ: GRADIENTBUTTON
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Gradient mygtuko kontrolė su High DPI palaikymu.
    /// </summary>
    /// <remarks>
    /// SKIRTUMAI NUO VEGASMENUBUTTON:
    /// - Palaiko scale parametrą High DPI ekranams
    /// - Naudojama tik MainMenuForm
    /// - Paprastesnis dizainas (be teksto šešėlio)
    /// </remarks>
    public class GradientButton : Button
    {
        // ───────────────────────────────────────────────────────────────────────
        // PRIVATŪS LAUKAI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Viršutinė gradient spalva.
        /// </summary>
        private readonly Color colorTop;

        /// <summary>
        /// Apatinė gradient spalva.
        /// </summary>
        private readonly Color colorBottom;

        /// <summary>
        /// Ar pelė virš mygtuko.
        /// </summary>
        private bool isHovering = false;

        /// <summary>
        /// DPI mastelio koeficientas.
        /// </summary>
        private readonly float _scale;

        // ───────────────────────────────────────────────────────────────────────
        // KONSTRUKTORIUS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria naują gradient mygtuką.
        /// </summary>
        /// <param name="top">Viršutinė gradient spalva</param>
        /// <param name="bottom">Apatinė gradient spalva</param>
        /// <param name="scale">DPI mastelio koeficientas (1.0 = 100%)</param>
        public GradientButton(Color top, Color bottom, float scale = 1.0f)
        {
            colorTop = top;
            colorBottom = bottom;
            _scale = scale;

            // ───────────────────────────────────────────────────────────────────
            // MYGTUKO STILIUS
            // ───────────────────────────────────────────────────────────────────
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.FlatAppearance.MouseOverBackColor = Color.Transparent;
            this.FlatAppearance.MouseDownBackColor = Color.Transparent;
            this.BackColor = Color.Transparent;
            this.Font = new Font("Georgia", 14, FontStyle.Bold);
            this.ForeColor = Color.White;
            this.Cursor = Cursors.Hand;
            this.Size = new Size((int)(200 * scale), (int)(50 * scale));

            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);

            // ───────────────────────────────────────────────────────────────────
            // HOVER EVENTAI
            // ───────────────────────────────────────────────────────────────────
            this.MouseEnter += (s, e) => { isHovering = true; this.Invalidate(); };
            this.MouseLeave += (s, e) => { isHovering = false; this.Invalidate(); };
        }

        // ───────────────────────────────────────────────────────────────────────
        // OVERRIDE: OnResize
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Pritaiko suapvalintą formą mygtukui.
        /// </summary>
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            int radius = (int)(12 * _scale);
            using GraphicsPath path = new();
            Rectangle rect = new(0, 0, this.Width, this.Height);
            int d = radius * 2;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            this.Region = new Region(path);
        }

        // ───────────────────────────────────────────────────────────────────────
        // OVERRIDE: OnPaint
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Piešia mygtuką su gradient fonu.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle rect = new(0, 0, this.Width - 1, this.Height - 1);
            int radius = (int)(12 * _scale);

            // ───────────────────────────────────────────────────────────────────
            // FORMA (SUAPVALINTI KAMPAI)
            // ───────────────────────────────────────────────────────────────────
            using GraphicsPath path = new();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            // ───────────────────────────────────────────────────────────────────
            // GRADIENT FONAS
            // ───────────────────────────────────────────────────────────────────
            Color top = isHovering ? ControlPaint.Light(colorTop, 0.2f) : colorTop;
            Color bottom = isHovering ? ControlPaint.Light(colorBottom, 0.2f) : colorBottom;

            using (LinearGradientBrush brush = new(rect, top, bottom, LinearGradientMode.Vertical))
                g.FillPath(brush, path);

            // ───────────────────────────────────────────────────────────────────
            // RĖMELIS
            // ───────────────────────────────────────────────────────────────────
            Color borderColor = isHovering ? Color.White : Color.FromArgb(150, 150, 150);
            using Pen pen = new(borderColor, 2);
            g.DrawPath(pen, path);

            // ───────────────────────────────────────────────────────────────────
            // TEKSTAS
            // ───────────────────────────────────────────────────────────────────
            StringFormat sf = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using SolidBrush textBrush = new(this.ForeColor);
            g.DrawString(this.Text, this.Font, textBrush, new Rectangle(0, 0, this.Width, this.Height), sf);
        }
    }
}
