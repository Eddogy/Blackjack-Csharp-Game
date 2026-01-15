// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                           CARDPANEL.CS                                    ║
// ║                     Kortos vizualizacijos kontrolė                        ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Custom Panel kontrolė reprezentuojanti žaidimo kortą.
//   Piešia kortą su rangu, mastimi ir atitinkama spalva.
//
// FUNKCIJOS:
//   - Atviros kortos piešimas (rangas + mastis)
//   - Uždengtos kortos piešimas (mėlynas fonas)
//   - Suapvalinti kampai
//   - Gradient fonas
//
// NAUDOJIMAS:
//   var cardPanel = new CardPanel(card);
//   var overlappingCard = new CardPanel(card, true, 2); // Split režimui
//
// ═══════════════════════════════════════════════════════════════════════════════

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Blackjack.Core;

namespace Blackjack.Controls
{
    // ═══════════════════════════════════════════════════════════════════════════
    // KLASĖ: CARDPANEL
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Kortos vizualizacijos kontrolė - piešia kortą su dizainu.
    /// </summary>
    /// <remarks>
    /// KORTOS DYDIS: 120x168 pikselių
    /// 
    /// ATVIRA KORTA:
    /// - Baltas fonas su gradient
    /// - Rangas viršutiniame kairiajame kampe
    /// - Mastis centre (didelis simbolis)
    /// - Raudonos kortos (♥♦) - raudona spalva
    /// - Juodos kortos (♠♣) - juoda spalva
    /// 
    /// UŽDENGTA KORTA:
    /// - Mėlynas gradient fonas
    /// - Jokio teksto
    /// </remarks>
    public class CardPanel : Panel
    {
        // ───────────────────────────────────────────────────────────────────────
        // PRIVATŪS LAUKAI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Kortos objektas su duomenimis.
        /// </summary>
        private readonly Card card;

        /// <summary>
        /// Ar korta yra overlapping režime (split rankoms).
        /// </summary>
        private readonly bool isOverlapping;

        /// <summary>
        /// Kortos pozicija overlapping sekoje.
        /// </summary>
        private readonly int overlapPosition;

        // ───────────────────────────────────────────────────────────────────────
        // KONSTRUKTORIUS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria naują kortos panelę.
        /// </summary>
        /// <param name="card">Kortos objektas</param>
        /// <param name="isOverlapping">Ar overlapping režimas (split)</param>
        /// <param name="overlapPosition">Pozicija overlapping sekoje</param>
        public CardPanel(Card card, bool isOverlapping = false, int overlapPosition = 0)
        {
            this.card = card;
            this.isOverlapping = isOverlapping;
            this.overlapPosition = overlapPosition;

            // ───────────────────────────────────────────────────────────────────
            // PANELĖS STILIUS
            // ───────────────────────────────────────────────────────────────────
            this.Size = new Size(120, 168);
            this.DoubleBuffered = true;
            this.BackColor = Color.Transparent;
            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        }

        // ───────────────────────────────────────────────────────────────────────
        // OVERRIDE: OnPaint
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Piešia kortą su visais elementais.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.HighQuality;

            Rectangle rect = new(0, 0, this.Width - 1, this.Height - 1);
            int radius = 10;
            int d = radius * 2;

            // ───────────────────────────────────────────────────────────────────
            // OVERLAPPING KOREGAVIMAS
            // ───────────────────────────────────────────────────────────────────
            // Kai kortos overlapping, viršutiniai kampai turi būti užpildyti
            if (isOverlapping && overlapPosition > 0)
            {
                using (SolidBrush filler = new(Color.FromArgb(235, 235, 235)))
                {
                    g.FillRectangle(filler, 0.5f, 0, radius - 0.5f, radius);
                    g.FillRectangle(filler, this.Width - radius, 0, radius - 1.0f, radius);
                }
            }

            // ───────────────────────────────────────────────────────────────────
            // KORTOS FORMA (SUAPVALINTI KAMPAI)
            // ───────────────────────────────────────────────────────────────────
            using GraphicsPath path = new();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();

            if (card.IsFaceDown)
            {
                // ───────────────────────────────────────────────────────────────
                // UŽDENGTA KORTA (MĖLYNAS FONAS)
                // ───────────────────────────────────────────────────────────────
                using LinearGradientBrush b = new(rect, Color.FromArgb(60, 100, 180), Color.FromArgb(30, 60, 120), LinearGradientMode.Vertical);
                g.FillPath(b, path);

                using Pen p = new(Color.FromArgb(80, 130, 200), 2);
                g.DrawPath(p, path);
            }
            else
            {
                // ───────────────────────────────────────────────────────────────
                // ATVIRA KORTA
                // ───────────────────────────────────────────────────────────────

                // Baltas fonas su gradient
                using LinearGradientBrush b = new(rect, Color.White, Color.FromArgb(240, 240, 240), LinearGradientMode.Vertical);
                g.FillPath(b, path);

                // Pilkas rėmelis
                using Pen p = new(Color.FromArgb(180, 180, 180), 1);
                g.DrawPath(p, path);

                // Spalva pagal mastį
                Color c = card.IsRed() ? Color.FromArgb(200, 30, 30) : Color.FromArgb(30, 30, 30);

                // Rangas viršuje kairėje
                using Font f = new("Georgia", 22, FontStyle.Bold);
                using SolidBrush sb = new(c);
                g.DrawString(card.GetRankText(), f, sb, 6, 4);

                // Mastis centre (didelis simbolis)
                using Font sf = new("Arial", 48, FontStyle.Bold);
                StringFormat fmt = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(card.GetSuitSymbol(), sf, sb, new Rectangle(0, 35, this.Width, this.Height - 35), fmt);
            }
        }
    }
}
