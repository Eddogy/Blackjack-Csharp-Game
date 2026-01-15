// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                         VEGASMENUBUTTON.CS                                ║
// ║                     Vegas stiliaus meniu mygtukas                         ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Custom Button kontrolė su Vegas kazino stiliaus dizainu.
//   Naudojama meniu, popup ir action mygtukams.
//
// FUNKCIJOS:
//   - Gradient fonas su hover efektu
//   - Suapvalinti kampai
//   - Šešėlinis tekstas
//   - Smooth animacija
//
// NAUDOJIMAS:
//   var btn = new VegasMenuButton(Color.Gold) { Text = "PLAY" };
//
// ═══════════════════════════════════════════════════════════════════════════════

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Blackjack.Controls
{
    // ═══════════════════════════════════════════════════════════════════════════
    // KLASĖ: VEGASMENUBUTTON
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Vegas stiliaus meniu mygtukas su gradient fonu ir hover efektu.
    /// </summary>
    /// <remarks>
    /// DIZAINO ELEMENTAI:
    /// - Gradient fonas (viršus šviesiau, apačia tamsiau)
    /// - Suapvalinti kampai (radius = 12px)
    /// - Baltas/pilkas rėmelis
    /// - Teksto šešėlis
    /// - Hover būsenoje šviesėja
    /// </remarks>
    public class VegasMenuButton : Button
    {
        // ───────────────────────────────────────────────────────────────────────
        // PRIVATŪS LAUKAI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Bazinė mygtuko spalva (gradient centras).
        /// </summary>
        private readonly Color baseColor;

        /// <summary>
        /// Ar pelė virš mygtuko (hover būsena).
        /// </summary>
        private bool isHovering = false;

        // ───────────────────────────────────────────────────────────────────────
        // KONSTRUKTORIUS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria naują Vegas stiliaus mygtuką.
        /// </summary>
        /// <param name="color">Bazinė mygtuko spalva</param>
        public VegasMenuButton(Color color)
        {
            this.baseColor = color;

            // ───────────────────────────────────────────────────────────────────
            // MYGTUKO STILIUS
            // ───────────────────────────────────────────────────────────────────
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.FlatAppearance.MouseOverBackColor = Color.Transparent;
            this.FlatAppearance.MouseDownBackColor = Color.Transparent;
            this.BackColor = Color.Transparent;
            this.Font = new Font("Georgia", 11, FontStyle.Bold);
            this.ForeColor = Color.White;
            this.Cursor = Cursors.Hand;
            this.Size = new Size(135, 55);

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
        /// Pritaiko suapvalintą formą mygtukui kai keičiamas dydis.
        /// </summary>
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            int radius = 12;
            using GraphicsPath path = new();
            Rectangle rect = new(0, 0, this.Width, this.Height);
            int d = radius * 2;

            // Suapvalinti kampai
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
        /// Piešia mygtuką su gradient fonu ir tekstu.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle rect = new(0, 0, this.Width - 1, this.Height - 1);
            int radius = 12;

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
            Color topColor = isHovering ? ControlPaint.Light(baseColor, 0.2f) : baseColor;
            Color bottomColor = isHovering ? baseColor : ControlPaint.Dark(baseColor, 0.2f);

            using (LinearGradientBrush brush = new(rect, topColor, bottomColor, LinearGradientMode.Vertical))
            {
                g.FillPath(brush, path);
            }

            // ───────────────────────────────────────────────────────────────────
            // RĖMELIS
            // ───────────────────────────────────────────────────────────────────
            Color borderColor = isHovering ? Color.White : Color.FromArgb(200, 200, 200);
            using (Pen pen = new(borderColor, 2))
            {
                g.DrawPath(pen, path);
            }

            // ───────────────────────────────────────────────────────────────────
            // TEKSTAS SU ŠEŠĖLIU
            // ───────────────────────────────────────────────────────────────────
            StringFormat sf = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            // Šešėlis
            using (SolidBrush shadowBrush = new(Color.FromArgb(50, 0, 0, 0)))
            {
                g.DrawString(this.Text, this.Font, shadowBrush, new Rectangle(1, 1, this.Width, this.Height), sf);
            }

            // Pagrindinis tekstas
            using (SolidBrush textBrush = new(this.ForeColor))
            {
                g.DrawString(this.Text, this.Font, textBrush, rect, sf);
            }
        }
    }
}
