// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                           SHOEPANEL.CS                                    ║
// ║                     Kortų bato vizualizacijos kontrolė                    ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Custom Panel kontrolė vizualizuojanti kortų batą (shoe).
//   Rodo likusių kortų kiekį ir cutting card poziciją.
//
// FUNKCIJOS:
//   - Vertikali juosta rodanti likusias kortas
//   - Spalva keičiasi pagal likusių kortų procentą
//   - Raudona linija žyminti cutting card poziciją
//   - Tekstas su tiksliu kortų skaičiumi
//
// NAUDOJIMAS:
//   shoePanel.CardsRemaining = 250;
//   shoePanel.TotalCards = 312;
//   shoePanel.CuttingCardPosition = 47;
//   shoePanel.Invalidate();
//
// ═══════════════════════════════════════════════════════════════════════════════

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Blackjack.Controls
{
    // ═══════════════════════════════════════════════════════════════════════════
    // KLASĖ: SHOEPANEL
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Kortų bato vizualizacijos kontrolė - rodo likusių kortų kiekį.
    /// </summary>
    /// <remarks>
    /// VIZUALIZACIJA:
    /// - Vertikali juosta užpildoma nuo apačios
    /// - Žalia: >60% kortų liko
    /// - Geltona: 30-60% kortų liko
    /// - Raudona: &lt;30% kortų liko
    /// 
    /// CUTTING CARD:
    /// Raudona horizontali linija žymi cutting card poziciją.
    /// Kai kortos pasiekia šią liniją, batas bus maišomas.
    /// </remarks>
    public class ShoePanel : Panel
    {
        // ───────────────────────────────────────────────────────────────────────
        // SAVYBĖS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Likusių kortų skaičius bate.
        /// </summary>
        public int CardsRemaining { get; set; }

        /// <summary>
        /// Bendras kortų skaičius bate (312 su 6 kaladėmis).
        /// </summary>
        public int TotalCards { get; set; }

        /// <summary>
        /// Cutting card pozicija (kortų skaičius nuo viršaus).
        /// </summary>
        public int CuttingCardPosition { get; set; }

        /// <summary>
        /// Ar cutting card dar yra bate (nėra pasiekta).
        /// </summary>
        public bool CuttingCardInShoe { get; set; }

        /// <summary>
        /// Ar rodyti cutting card UI (raudoną liniją).
        /// </summary>
        public bool CuttingCardVisible { get; set; }

        // ───────────────────────────────────────────────────────────────────────
        // KONSTRUKTORIUS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria naują bato panelę.
        /// </summary>
        public ShoePanel()
        {
            this.DoubleBuffered = true;
            this.BackColor = Color.FromArgb(30, 30, 30);
        }

        // ───────────────────────────────────────────────────────────────────────
        // OVERRIDE: OnPaint
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Piešia bato vizualizaciją.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (TotalCards == 0) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.HighQuality;

            int margin = 5;
            int h = this.Height - (margin * 2);

            // ───────────────────────────────────────────────────────────────────
            // FONAS (TAMSUS STAČIAKAMPIS)
            // ───────────────────────────────────────────────────────────────────
            using (SolidBrush b = new(Color.FromArgb(20, 20, 20)))
                g.FillRectangle(b, margin, margin, this.Width - margin * 2, h);

            // ───────────────────────────────────────────────────────────────────
            // UŽPILDYMAS (KORTŲ KIEKIS)
            // ───────────────────────────────────────────────────────────────────
            float pct = (float)CardsRemaining / TotalCards;
            int fillH = (int)(h * pct);

            // Spalva pagal procentą
            Color fillC = pct > 0.6f
                ? Color.FromArgb(46, 180, 100)   // Žalia (>60%)
                : (pct > 0.3f
                    ? Color.FromArgb(220, 180, 40)  // Geltona (30-60%)
                    : Color.FromArgb(200, 60, 50)); // Raudona (<30%)

            if (fillH > 0)
            {
                int y = (this.Height - margin) - fillH;
                using LinearGradientBrush b = new(
                    new Rectangle(margin, y, this.Width - margin * 2, fillH),
                    ControlPaint.Light(fillC, 0.3f),
                    fillC,
                    LinearGradientMode.Vertical);
                g.FillRectangle(b, margin, y, this.Width - margin * 2, fillH);
            }

            // ───────────────────────────────────────────────────────────────────
            // RĖMELIS
            // ───────────────────────────────────────────────────────────────────
            using (Pen p = new(Color.FromArgb(150, 150, 150), 2))
                g.DrawRectangle(p, margin, margin, this.Width - margin * 2, h);

            // ───────────────────────────────────────────────────────────────────
            // CUTTING CARD LINIJA (RAUDONA)
            // ───────────────────────────────────────────────────────────────────
            if (CuttingCardInShoe && CuttingCardPosition > 0)
            {
                // Skaičiuojame poziciją nuo viršaus
                float cutPct = (float)CuttingCardPosition / TotalCards;

                // Verčiame į pikselius
                int cutPixelOffset = (int)(h * cutPct);

                // Tiksli vieta: paraštė + atstumas
                int cutY = margin + cutPixelOffset;

                // Piešiame raudoną liniją
                using Pen p = new(Color.FromArgb(220, 50, 50), 3);
                g.DrawLine(p, margin, cutY, this.Width - margin, cutY);
            }

            // ───────────────────────────────────────────────────────────────────
            // TEKSTAS (KORTŲ SKAIČIUS)
            // ───────────────────────────────────────────────────────────────────
            string txt = $"{CardsRemaining}/{TotalCards}";
            using Font f = new("Georgia", 14, FontStyle.Bold);
            SizeF sz = g.MeasureString(txt, f);
            float tx = (this.Width - sz.Width) / 2;
            float ty = this.Height - sz.Height - 10;

            // Šešėlis
            using (SolidBrush b = new(Color.FromArgb(150, 0, 0, 0)))
                g.DrawString(txt, f, b, tx + 1, ty + 1);

            // Tekstas
            using (SolidBrush b = new(Color.White))
                g.DrawString(txt, f, b, tx, ty);
        }
    }
}
