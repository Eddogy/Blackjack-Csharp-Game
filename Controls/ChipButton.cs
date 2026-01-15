// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                           CHIPBUTTON.CS                                   ║
// ║                     Kazino žetono mygtukas                                ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Custom Button kontrolė reprezentuojanti kazino žetoną.
//   Naudojama statymų pasirinkimui.
//
// FUNKCIJOS:
//   - Apvalus kazino žetono dizainas
//   - Dekoratyviniai kortų simboliai (♠♥♣♦)
//   - Gradient fonas su hover efektu
//   - Šešėlis ir 3D efektas
//
// NAUDOJIMAS:
//   var chip = new ChipButton(100, Color.Black, Color.White);
//
// ═══════════════════════════════════════════════════════════════════════════════

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Blackjack.Controls
{
    // ═══════════════════════════════════════════════════════════════════════════
    // KLASĖ: CHIPBUTTON
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Kazino žetono mygtukas su apvaliu dizainu ir dekoratyviniais simboliais.
    /// </summary>
    /// <remarks>
    /// DIZAINO ELEMENTAI:
    /// - Apvali forma
    /// - Gradient fonas
    /// - Vidinis ir išorinis apskritimas
    /// - 12 kortų simbolių (♠♥♣♦) aplink kraštą
    /// - Teksto šešėlis
    /// </remarks>
    public class ChipButton : Button
    {
        // ───────────────────────────────────────────────────────────────────────
        // PRIVATŪS LAUKAI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Žetono nominali vertė.
        /// </summary>
        private readonly int value;

        /// <summary>
        /// Žetono spalva.
        /// </summary>
        private readonly Color chipColor;

        /// <summary>
        /// Teksto spalva ant žetono.
        /// </summary>
        private readonly Color textColor;

        /// <summary>
        /// Ar pelė virš žetono.
        /// </summary>
        private bool isHovering = false;

        /// <summary>
        /// Kortų simboliai dekoracijai.
        /// </summary>
        private readonly string[] suitSymbols = ["♠", "♥", "♣", "♦"];

        // ───────────────────────────────────────────────────────────────────────
        // KONSTRUKTORIUS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria naują žetono mygtuką.
        /// </summary>
        /// <param name="value">Žetono nominali vertė ($)</param>
        /// <param name="color">Žetono spalva</param>
        /// <param name="textColor">Teksto spalva</param>
        public ChipButton(int value, Color color, Color textColor)
        {
            this.value = value;
            this.chipColor = color;
            this.textColor = textColor;

            // ───────────────────────────────────────────────────────────────────
            // MYGTUKO STILIUS
            // ───────────────────────────────────────────────────────────────────
            this.Size = new Size(130, 130);
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.FlatAppearance.MouseOverBackColor = Color.Transparent;
            this.FlatAppearance.MouseDownBackColor = Color.Transparent;
            this.Cursor = Cursors.Hand;
            this.Font = new Font("Georgia", 11, FontStyle.Bold);
            this.ForeColor = textColor;

            // Fonas atitinka chip panel spalvą
            this.BackColor = Color.FromArgb(100, 50, 20);

            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.SetStyle(ControlStyles.Opaque, false);
            this.SetStyle(ControlStyles.ResizeRedraw, true);
            this.DoubleBuffered = true;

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
        /// Pritaiko apvalią formą žetonui.
        /// </summary>
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            using GraphicsPath path = new();
            path.AddEllipse(0, 0, this.Width, this.Height);
            this.Region = new Region(path);
        }

        // ───────────────────────────────────────────────────────────────────────
        // OVERRIDE: OnPaint
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Piešia žetoną su visais dekoratyviniais elementais.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int size = Math.Min(this.Width, this.Height) - 4;
            Rectangle rect = new((this.Width - size) / 2, (this.Height - size) / 2, size, size);
            Point center = new(this.Width / 2, this.Height / 2);

            // ───────────────────────────────────────────────────────────────────
            // ŠEŠĖLIS
            // ───────────────────────────────────────────────────────────────────
            using (SolidBrush shadowBrush = new(Color.FromArgb(60, 0, 0, 0)))
            {
                g.FillEllipse(shadowBrush, rect.X + 3, rect.Y + 3, size, size);
            }

            // ───────────────────────────────────────────────────────────────────
            // PAGRINDINIS APSKRITIMAS (GRADIENT)
            // ───────────────────────────────────────────────────────────────────
            Color topColor = isHovering ? ControlPaint.Light(chipColor, 0.3f) : ControlPaint.Light(chipColor, 0.1f);
            Color bottomColor = isHovering ? chipColor : ControlPaint.Dark(chipColor, 0.1f);

            using (LinearGradientBrush brush = new(rect, topColor, bottomColor, LinearGradientMode.Vertical))
            {
                g.FillEllipse(brush, rect);
            }

            // ───────────────────────────────────────────────────────────────────
            // DEKORATYVINIAI SIMBOLIAI
            // ───────────────────────────────────────────────────────────────────
            DrawDecorativeSymbols(g, center, size);

            // ───────────────────────────────────────────────────────────────────
            // VIDINIS APSKRITIMAS
            // ───────────────────────────────────────────────────────────────────
            Color innerColor = (value == 5) ? Color.FromArgb(80, 0, 0, 0) : Color.FromArgb(120, 255, 255, 255);
            int innerSize = size - 40;
            Rectangle innerRect = new(center.X - innerSize / 2, center.Y - innerSize / 2, innerSize, innerSize);

            using (SolidBrush centerBrush = new(ControlPaint.Light(chipColor, value == 5 ? 0.05f : -0.05f)))
            {
                g.FillEllipse(centerBrush, innerRect);
            }

            using (Pen innerPen = new(innerColor, 2f))
            {
                g.DrawEllipse(innerPen, innerRect);
            }

            // ───────────────────────────────────────────────────────────────────
            // IŠORINIS RĖMELIS
            // ───────────────────────────────────────────────────────────────────
            using (Pen outerPen = new(Color.FromArgb(200, ControlPaint.Dark(chipColor, 0.4f)), 3f))
            {
                g.DrawEllipse(outerPen, rect.X + 1.5f, rect.Y + 1.5f, rect.Width - 3f, rect.Height - 3f);
            }

            // ───────────────────────────────────────────────────────────────────
            // VERTĖS TEKSTAS
            // ───────────────────────────────────────────────────────────────────
            StringFormat sf = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            string text = $"${value}";

            // Šešėlis (tik baltiems žetonams)
            if (textColor == Color.White && value != 5)
            {
                using (SolidBrush shadowBrush = new(Color.FromArgb(100, 0, 0, 0)))
                {
                    g.DrawString(text, this.Font, shadowBrush, new Rectangle(rect.X + 1, rect.Y + 1, rect.Width, rect.Height), sf);
                }
            }

            // Pagrindinis tekstas
            using (SolidBrush textBrush = new(textColor))
            {
                g.DrawString(text, this.Font, textBrush, rect, sf);
            }
        }

        // ───────────────────────────────────────────────────────────────────────
        // PRIVATUS METODAS: DrawDecorativeSymbols
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Piešia dekoratyvinius kortų simbolius aplink žetono kraštą.
        /// </summary>
        private void DrawDecorativeSymbols(Graphics g, Point center, int size)
        {
            int numSymbols = 12;
            float angleStep = 360f / numSymbols;
            float radius = size * 0.38f;

            using Font symbolFont = new("Arial", 14, FontStyle.Bold);
            using SolidBrush symbolBrush = new(textColor);
            StringFormat sf = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            GraphicsState state = g.Save();
            g.TranslateTransform(center.X, center.Y);

            for (int i = 0; i < numSymbols; i++)
            {
                string symbol = suitSymbols[i % suitSymbols.Length];
                g.RotateTransform(angleStep);
                g.DrawString(symbol, symbolFont, symbolBrush, new RectangleF(-10, -radius - 10, 20, 20), sf);
            }

            g.Restore(state);
        }
    }
}
