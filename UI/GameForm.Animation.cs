// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                      GAMEFORM.ANIMATION.CS                                ║
// ║                     Animacijos ir piešimo metodai                         ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Šis partial failas saugo visą piešimo ir animacijos logiką:
//   - Formos fono piešimas
//   - Panelių gradient piešimas
//   - Kortų piešimas (overlapping, split)
//   - Popup langų piešimas
//
// ═══════════════════════════════════════════════════════════════════════════════

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Blackjack.Controls;
using Blackjack.Core;

namespace Blackjack.UI
{
    // ═══════════════════════════════════════════════════════════════════════════
    // PARTIAL KLASĖ: GAMEFORM - ANIMACIJOS IR PIEŠIMAS
    // ═══════════════════════════════════════════════════════════════════════════

    public partial class GameForm
    {
        // ───────────────────────────────────────────────────────────────────────
        // METODAS: GameForm_Paint
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Piešia formos foną su gradient efektu.
        /// </summary>
        private void GameForm_Paint(object? sender, PaintEventArgs e)
        {
            frameCount++;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // ───────────────────────────────────────────────────────────────────
            // RADIALINIS GRADIENT FONAS
            // ───────────────────────────────────────────────────────────────────
            using GraphicsPath path = new();
            path.AddEllipse(-200, -100, this.Width + 400, this.Height + 200);

            using PathGradientBrush brush = new(path);
            brush.CenterColor = Color.FromArgb(35, 110, 65);
            brush.SurroundColors = [Color.FromArgb(15, 60, 35)];

            g.FillRectangle(new SolidBrush(TableGreen), this.ClientRectangle);
            g.FillPath(brush, path);
        }

        // ───────────────────────────────────────────────────────────────────────
        // PANELIŲ PAINT METODAI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Piešia viršutinės panelės gradient.
        /// </summary>
        private void TopPanel_Paint(object? sender, PaintEventArgs e)
        {
            DrawGradient(e.Graphics, topPanel.ClientRectangle,
                Color.FromArgb(25, 70, 45), Color.FromArgb(10, 45, 25));
        }

        /// <summary>
        /// Piešia žetonų panelės gradient.
        /// </summary>
        private void ChipPanel_Paint(object? sender, PaintEventArgs e)
        {
            DrawGradient(e.Graphics, chipPanel.ClientRectangle,
                Color.FromArgb(120, 60, 25), Color.FromArgb(80, 40, 15));
        }

        /// <summary>
        /// Piešia veiksmų panelės gradient.
        /// </summary>
        private void ActionPanel_Paint(object? sender, PaintEventArgs e)
        {
            DrawGradient(e.Graphics, actionPanel.ClientRectangle,
                Color.FromArgb(90, 45, 18), Color.FromArgb(55, 28, 10));
        }

        /// <summary>
        /// Piešia vertikalų gradient.
        /// </summary>
        /// <remarks>
        /// Naudojamas TopPanel_Paint, ChipPanel_Paint ir ActionPanel_Paint metoduose.
        /// Sukuria sklandų vertikalų perėjimą tarp dviejų spalvų.
        /// </remarks>
        /// <param name="g">Graphics objektas piešimui</param>
        /// <param name="rect">Piešimo sritis</param>
        /// <param name="top">Viršutinė gradient spalva</param>
        /// <param name="bottom">Apatinė gradient spalva</param>
        private static void DrawGradient(Graphics g, Rectangle rect, Color top, Color bottom)
        {
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            using LinearGradientBrush brush = new(rect, top, bottom, LinearGradientMode.Vertical);
            g.FillRectangle(brush, rect);
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: RedCardPanel_Paint
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Piešia raudonąją cutting card.
        /// </summary>
        private void RedCardPanel_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using GraphicsPath path = GetRoundedRectPath(
                new Rectangle(0, 0, redCardPanel.Width - 1, redCardPanel.Height - 1), 5);
            using SolidBrush brush = new(RedColor);
            e.Graphics.FillPath(brush, path);
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: PopupPanel_Paint
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Piešia popup panelę su auksiniu rėmeliu.
        /// </summary>
        private void PopupPanel_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel panel) return;

            e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using GraphicsPath path = GetRoundedRectPath(
                new Rectangle(0, 0, panel.Width - 1, panel.Height - 1), 15);

            panel.Region = new Region(path);

            using Pen pen = new(GoldColor, 3);
            e.Graphics.DrawPath(pen, path);
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: GetRoundedRectPath
        // ───────────────────────────────────────────────────────────────────────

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
        // METODAS: DrawNCards
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Piešia nurodytą kortų skaičių į panelę (horizontaliai).
        /// </summary>
        /// <param name="panel">Tikslinė panelė</param>
        /// <param name="hand">Rankos objektas</param>
        /// <param name="count">Kiek kortų piešti</param>
        private static void DrawNCards(Panel panel, Hand hand, int count)
        {
            panel.Controls.Clear();

            int cardsToShow = Math.Min(count, hand.Cards.Count);
            int cardWidth = 120;
            int gap = cardsToShow >= 5 ? 5 : 10;

            // Centruojame kortas panelėje
            int startX = (panel.Width - ((cardWidth * cardsToShow) + (gap * (cardsToShow - 1)))) / 2;

            for (int i = 0; i < cardsToShow; i++)
            {
                var p = new CardPanel(hand.Cards[i])
                {
                    Location = new Point(startX + i * (cardWidth + gap), 0)
                };
                panel.Controls.Add(p);
            }
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: DrawOverlappingCards
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Piešia visas kortas su overlapping efektu.
        /// </summary>
        private static void DrawOverlappingCards(Panel panel, Hand hand)
        {
            DrawNCards(panel, hand, hand.Cards.Count);
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: DrawSplitCards
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Piešia split rankas (vertikaliai).
        /// </summary>
        /// <param name="leftPanel">Kairė panelė (main hand)</param>
        /// <param name="leftHand">Pagrindinė ranka</param>
        /// <param name="rightPanel">Dešinė panelė (split hand)</param>
        /// <param name="rightHand">Split ranka</param>
        private static void DrawSplitCards(Panel leftPanel, Hand leftHand, Panel rightPanel, Hand rightHand)
        {
            // ───────────────────────────────────────────────────────────────────
            // KAIRĖ RANKA (MAIN HAND)
            // Kortos piešiamos vertikaliai su 40px tarpu tarp jų.
            // Kiekviena korta šiek tiek dengia ankstesnę (overlapping efektas).
            // ───────────────────────────────────────────────────────────────────
            leftPanel.Controls.Clear();
            for (int i = 0; i < leftHand.Cards.Count; i++)
            {
                var p = new CardPanel(leftHand.Cards[i], true, i)
                {
                    // Centruota kortelė panelėje: (150-120)/2 = 15
                    Location = new Point(15, i * 40)
                };
                leftPanel.Controls.Add(p);
                p.BringToFront();
            }

            // ───────────────────────────────────────────────────────────────────
            // DEŠINĖ RANKA (SPLIT HAND)
            // Analogiškas piešimas kaip kairėje rankoje.
            // ───────────────────────────────────────────────────────────────────
            rightPanel.Controls.Clear();
            for (int i = 0; i < rightHand.Cards.Count; i++)
            {
                var p = new CardPanel(rightHand.Cards[i], true, i)
                {
                    Location = new Point(15, i * 40)
                };
                rightPanel.Controls.Add(p);
                p.BringToFront();
            }
        }
    }
}
