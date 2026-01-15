// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                          GAMEFORM.UI.CS                                   ║
// ║                     UI komponentų inicializacija                          ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Šis partial failas saugo visą UI inicializacijos logiką:
//   - Panelių kūrimas
//   - Mygtukų kūrimas
//   - Labels kūrimas
//   - Popup langų kūrimas
//   - Pozicionavimas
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
    // PARTIAL KLASĖ: GAMEFORM - UI INICIALIZACIJA
    // ═══════════════════════════════════════════════════════════════════════════

    public partial class GameForm
    {
        // ───────────────────────────────────────────────────────────────────────
        // METODAS: InitializeUI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Inicializuoja visus UI komponentus.
        /// </summary>
        private void InitializeUI()
        {
            // ───────────────────────────────────────────────────────────────────
            // VIRŠUTINĖ PANELĖ (BALANCE, MESSAGE, MENU)
            // ───────────────────────────────────────────────────────────────────
            topPanel = new Panel
            {
                Height = 60,
                Dock = DockStyle.Top,
                BackColor = DarkGreen
            };
            topPanel.Paint += TopPanel_Paint;
            this.Controls.Add(topPanel);

            lblBalance = CreateLabel("BALANCE: $100", 16, GoldColor, new Point(20, 15));
            topPanel.Controls.Add(lblBalance);

            lblMessage = new Label
            {
                Text = "PLACE YOUR BET",
                Font = new Font("Georgia", 18, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 60,
                Width = 600,
                Location = new Point(0, 0),
                BackColor = Color.Transparent
            };
            topPanel.Controls.Add(lblMessage);

            lblErrorMsg = CreateLabel("", 12, RedColor, new Point(0, 0));
            lblErrorMsg.Visible = false;
            topPanel.Controls.Add(lblErrorMsg);

            btnMenu = new VegasMenuButton(GoldColor) { Text = "☰ MENU", Size = new Size(120, 45), Top = 10 };
            btnMenu.Click += (s, e) => this.Close();
            topPanel.Controls.Add(btnMenu);

            btnRules = new VegasMenuButton(GoldColor) { Text = "📖 RULES", Size = new Size(120, 45), Top = 10 };
            btnRules.Click += (s, e) => { rulesPanel.Visible = !rulesPanel.Visible; rulesPanel.BringToFront(); };
            topPanel.Controls.Add(btnRules);

            // ───────────────────────────────────────────────────────────────────
            // DEALER SEKCIJA
            // ───────────────────────────────────────────────────────────────────
            lblDealerTitle = CreateLabel("═══ DEALER ═══", 16, GoldColor, Point.Empty);
            lblDealerTitle.Font = new Font("Georgia", 16, FontStyle.Bold | FontStyle.Italic);
            this.Controls.Add(lblDealerTitle);

            lblDealerValue = CreateLabel("", 14, Color.White, Point.Empty);
            this.Controls.Add(lblDealerValue);

            dealerPanel = new Panel
            {
                Size = new Size(900, 250),
                BackColor = Color.Transparent
            };
            this.Controls.Add(dealerPanel);

            // ───────────────────────────────────────────────────────────────────
            // PLAYER SEKCIJA
            // ───────────────────────────────────────────────────────────────────
            lblPlayerTitle = CreateLabel("═══ PLAYER ═══", 16, GoldColor, Point.Empty);
            lblPlayerTitle.Font = new Font("Georgia", 16, FontStyle.Bold | FontStyle.Italic);
            this.Controls.Add(lblPlayerTitle);

            lblPlayerValue = CreateLabel("", 14, Color.White, Point.Empty);
            this.Controls.Add(lblPlayerValue);

            playerPanel = new Panel
            {
                Size = new Size(900, 250),
                BackColor = Color.Transparent
            };
            this.Controls.Add(playerPanel);

            // ───────────────────────────────────────────────────────────────────
            // SPLIT SEKCIJA
            // ───────────────────────────────────────────────────────────────────
            lblSplitTitle = CreateLabel("═══ SPLIT HAND ═══", 16, Color.Orange, Point.Empty);
            lblSplitTitle.Font = new Font("Georgia", 16, FontStyle.Bold | FontStyle.Italic);
            lblSplitTitle.Visible = false;
            this.Controls.Add(lblSplitTitle);

            lblSplitValue = CreateLabel("", 14, Color.White, Point.Empty);
            lblSplitValue.Visible = false;
            this.Controls.Add(lblSplitValue);

            splitPanel = new Panel { Size = new Size(150, 500), BackColor = Color.Transparent, Visible = false };
            this.Controls.Add(splitPanel);

            // ───────────────────────────────────────────────────────────────────
            // APATINĖS PANELĖS (CHIPS, ACTIONS)
            // ───────────────────────────────────────────────────────────────────
            chipPanel = new Panel { Height = 150, Dock = DockStyle.Bottom, BackColor = Color.FromArgb(100, 50, 20) };
            chipPanel.Paint += ChipPanel_Paint;
            this.Controls.Add(chipPanel);

            actionPanel = new Panel { Height = 90, Dock = DockStyle.Bottom, BackColor = Color.FromArgb(70, 35, 15) };
            actionPanel.Paint += ActionPanel_Paint;
            this.Controls.Add(actionPanel);

            // ───────────────────────────────────────────────────────────────────
            // SHOE IR RED CARD
            // ───────────────────────────────────────────────────────────────────
            lblShoeTitle = CreateLabel("SHOE", 18, GoldColor, Point.Empty);
            this.Controls.Add(lblShoeTitle);

            shoePanel = new ShoePanel { Size = new Size(120, 300), TotalCards = 312, CardsRemaining = 312 };
            this.Controls.Add(shoePanel);

            redCardPanel = new Panel { Size = new Size(50, 70), BackColor = RedColor, Visible = false };
            redCardPanel.Paint += RedCardPanel_Paint;
            Label redCardLabel = new()
            {
                Text = "Cut\nCard",
                Font = new Font("Arial", 7, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(50, 70),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };
            redCardPanel.Controls.Add(redCardLabel);
            this.Controls.Add(redCardPanel);

            // ───────────────────────────────────────────────────────────────────
            // KITI KOMPONENTAI
            // ───────────────────────────────────────────────────────────────────
            InitializeCardCounter();
            CreateInsurancePanel();
            CreateSplitConfirmPanel();
            CreateCuttingCardPanel();
            CreateRulesPanel();
            CreateChipButtons();
            CreateActionButtons();
            RepositionControls();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: CreateLabel (HELPER)
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria standartinį label su nurodytais parametrais.
        /// </summary>
        private static Label CreateLabel(string text, float size, Color color, Point loc)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Georgia", size, FontStyle.Bold),
                ForeColor = color,
                Location = loc,
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: InitializeCardCounter
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Inicializuoja kortų skaičiuoklio labels.
        /// </summary>
        private void InitializeCardCounter()
        {
            lblCardsTitle = CreateLabel("CARDS", 18, GoldColor, Point.Empty);
            this.Controls.Add(lblCardsTitle);

            Rank[] ranks = [Rank.Ace, Rank.King, Rank.Queen, Rank.Jack, Rank.Ten,
                           Rank.Nine, Rank.Eight, Rank.Seven, Rank.Six,
                           Rank.Five, Rank.Four, Rank.Three, Rank.Two];

            foreach (var rank in ranks)
            {
                string rankText = rank == Rank.Ace ? "A" :
                                 rank == Rank.King ? "K" :
                                 rank == Rank.Queen ? "Q" :
                                 rank == Rank.Jack ? "J" :
                                 ((int)rank).ToString(System.Globalization.CultureInfo.InvariantCulture);

                var lbl = CreateLabel($"{rankText}: 24/24", 12, Color.White, Point.Empty);
                cardCountLabels[rank] = lbl;
                this.Controls.Add(lbl);
            }
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: CreateChipButtons
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria žetonų mygtukus.
        /// </summary>
        private void CreateChipButtons()
        {
            var chipConfigs = new[]
            {
                (5, ColorScheme.Chip5Color, Color.White),
                (10, ColorScheme.Chip10Color, Color.White),
                (20, ColorScheme.Chip20Color, Color.White),
                (50, ColorScheme.Chip50Color, Color.White),
                (100, ColorScheme.Chip100Color, Color.White)
            };

            foreach (var (value, color, textColor) in chipConfigs)
            {
                var btn = new ChipButton(value, color, textColor);
                btn.Click += (s, e) => OnChipClick(value);
                chipButtons.Add(btn);
                chipPanel.Controls.Add(btn);
            }

            btnClearBet = new VegasMenuButton(RedColor) { Text = "CLEAR", Size = new Size(100, 50) };
            btnClearBet.Click += (s, e) => { pendingBet = 0; UpdateUI(); };
            chipPanel.Controls.Add(btnClearBet);
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: CreateActionButtons
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria veiksmų mygtukus.
        /// </summary>
        private void CreateActionButtons()
        {
            btnDeal = new VegasMenuButton(ColorScheme.DealButtonColor) { Text = "DEAL", Size = new Size(135, 55), Visible = false };
            btnDeal.Click += BtnDeal_Click;
            actionPanel.Controls.Add(btnDeal);

            btnHit = new VegasMenuButton(ColorScheme.HitButtonColor) { Text = "HIT", Size = new Size(135, 55), Visible = false };
            btnHit.Click += async (s, e) => await HandleHit();
            actionPanel.Controls.Add(btnHit);

            btnStand = new VegasMenuButton(ColorScheme.StandButtonColor) { Text = "STAND", Size = new Size(135, 55), Visible = false };
            btnStand.Click += async (s, e) => await HandleStand();
            actionPanel.Controls.Add(btnStand);

            btnDouble = new VegasMenuButton(ColorScheme.DoubleButtonColor) { Text = "DOUBLE", Size = new Size(135, 55), Visible = false };
            btnDouble.Click += async (s, e) => await HandleDouble();
            actionPanel.Controls.Add(btnDouble);

            btnSplit = new VegasMenuButton(ColorScheme.SplitButtonColor) { Text = "SPLIT", Size = new Size(135, 55), Visible = false };
            btnSplit.Click += (s, e) => HandleSplit();
            actionPanel.Controls.Add(btnSplit);

            btnCashOut = new VegasMenuButton(ColorScheme.CashOutButtonColor) { Text = "CASH OUT", Size = new Size(135, 55), Visible = false };
            btnCashOut.Click += async (s, e) => await HandleCashOut();
            actionPanel.Controls.Add(btnCashOut);

            btnNewRound = new VegasMenuButton(ColorScheme.NewRoundButtonColor) { Text = "NEW ROUND", Size = new Size(160, 55), Visible = false };
            btnNewRound.Click += (s, e) => { game.NewRound(); pendingBet = 0; ClearTable(); UpdateUI(); };
            actionPanel.Controls.Add(btnNewRound);
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: CreateInsurancePanel
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria Insurance popup panelį.
        /// </summary>
        private void CreateInsurancePanel()
        {
            insurancePanel = new Panel { Size = new Size(700, 350), BackColor = PanelDark, Visible = false };
            insurancePanel.Paint += PopupPanel_Paint;

            Label titleLbl = new()
            {
                Text = "━━━ INSURANCE ━━━",
                Font = new Font("Georgia", 20, FontStyle.Bold | FontStyle.Italic),
                ForeColor = GoldColor,
                AutoSize = true,
                BackColor = Color.Transparent
            };
            insurancePanel.Controls.Add(titleLbl);
            titleLbl.Left = (insurancePanel.Width - titleLbl.PreferredWidth) / 2;
            titleLbl.Top = 25;

            lblInsuranceInfo = new Label
            {
                Text = "",
                Font = new Font("Georgia", 14),
                ForeColor = Color.White,
                Location = new Point(30, 80),
                Size = new Size(640, 150),
                TextAlign = ContentAlignment.TopCenter,
                BackColor = Color.Transparent
            };
            insurancePanel.Controls.Add(lblInsuranceInfo);

            btnInsYes = new VegasMenuButton(WinGreen) { Text = "YES", Size = new Size(200, 60), Location = new Point(100, 260) };
            btnInsYes.Click += async (s, e) => await HandleInsuranceYes();
            insurancePanel.Controls.Add(btnInsYes);

            btnInsNo = new VegasMenuButton(RedColor) { Text = "NO", Size = new Size(200, 60), Location = new Point(400, 260) };
            btnInsNo.Click += async (s, e) => await HandleInsuranceNo();
            insurancePanel.Controls.Add(btnInsNo);

            this.Controls.Add(insurancePanel);
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: CreateSplitConfirmPanel
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria Split patvirtinimo popup panelį.
        /// </summary>
        private void CreateSplitConfirmPanel()
        {
            splitConfirmPanel = new Panel { Size = new Size(700, 450), BackColor = PanelDark, Visible = false };
            splitConfirmPanel.Paint += PopupPanel_Paint;

            Label titleLbl = new()
            {
                Text = "━━━ SPLIT HAND ━━━",
                Font = new Font("Georgia", 22, FontStyle.Bold | FontStyle.Italic),
                ForeColor = GoldColor,
                AutoSize = true,
                BackColor = Color.Transparent
            };
            splitConfirmPanel.Controls.Add(titleLbl);
            titleLbl.Left = (splitConfirmPanel.Width - titleLbl.PreferredWidth) / 2;
            titleLbl.Top = 25;

            lblSplitInfo = new Label
            {
                Text = "",
                Font = new Font("Georgia", 14),
                ForeColor = Color.White,
                Location = new Point(30, 80),
                Size = new Size(640, 260),
                TextAlign = ContentAlignment.TopCenter,
                BackColor = Color.Transparent
            };
            splitConfirmPanel.Controls.Add(lblSplitInfo);

            btnSplitYes = new VegasMenuButton(WinGreen) { Text = "SPLIT", Size = new Size(200, 60), Location = new Point(100, 360) };
            btnSplitYes.Click += async (s, e) => await HandleSplitConfirmed();
            splitConfirmPanel.Controls.Add(btnSplitYes);

            btnSplitNo = new VegasMenuButton(RedColor) { Text = "CANCEL", Size = new Size(200, 60), Location = new Point(400, 360) };
            btnSplitNo.Click += (s, e) => { splitConfirmPanel.Visible = false; };
            splitConfirmPanel.Controls.Add(btnSplitNo);

            this.Controls.Add(splitConfirmPanel);
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: CreateCuttingCardPanel
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria Cutting Card popup panelį.
        /// </summary>
        private void CreateCuttingCardPanel()
        {
            cuttingCardPanel = new Panel { Size = new Size(600, 200), BackColor = PanelDark, Visible = false };
            cuttingCardPanel.Paint += PopupPanel_Paint;

            Label infoLbl = new()
            {
                Text = "Cutting card has been drawn.\n\nThe dealer will change the shoe after this round.",
                Font = new Font("Georgia", 13),
                ForeColor = Color.White,
                Location = new Point(50, 40),
                Size = new Size(500, 90),
                TextAlign = ContentAlignment.TopCenter,
                BackColor = Color.Transparent
            };
            cuttingCardPanel.Controls.Add(infoLbl);

            btnCuttingCardOk = new VegasMenuButton(WinGreen) { Text = "OK", Size = new Size(200, 50), Location = new Point(200, 130) };
            btnCuttingCardOk.Click += (s, e) => { cuttingCardPanel.Visible = false; };
            cuttingCardPanel.Controls.Add(btnCuttingCardOk);

            this.Controls.Add(cuttingCardPanel);
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: CreateRulesPanel
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria Rules popup panelį.
        /// </summary>
        private void CreateRulesPanel()
        {
            rulesPanel = new Panel { Size = new Size(960, 790), BackColor = PanelDark, Visible = false };
            rulesPanel.Paint += PopupPanel_Paint;

            Label titleLbl = new() { Text = "━━━ BLACKJACK RULES ━━━", Font = new Font("Georgia", 20, FontStyle.Bold | FontStyle.Italic), ForeColor = GoldColor, AutoSize = true, BackColor = Color.Transparent };
            rulesPanel.Controls.Add(titleLbl);
            titleLbl.Left = (rulesPanel.Width - titleLbl.Width) / 2;
            titleLbl.Top = 15;

            Panel scrollPanel = new() { Location = new Point(20, 60), Size = new Size(920, 600), AutoScroll = true, BackColor = Color.FromArgb(40, 40, 40) };

            string rulesText = @"🎯 TIKSLAS
Laimėti prieš kortų dalintoją surinkus rankos vertę artimesnę 21, bet neviršijant 21

🃏 KORTŲ VERTĖS
• Skaitmeninės kortos (2-10): Nominalinė vertė
• Figūrinės kortos (J, Q, K): 10 taškų
• Tūzas: 1 arba 11 taškų (priklausomai, kuri vertė geresnė)

🎲 ŽAIDIMO EIGA
1. Pastatykite statymą naudodami žetonus ($5, $10, $20, $50, $100)
2. Paspauskite DEAL ir gausite 2 kortas (kortų dalintojas gauna 1 atvirą ir 1 uždengtą)
3. Pasirinkite veiksmą

⚡ ŽAIDĖJO VEIKSMAI
• HIT: Paimti papildomą kortą
• STAND: Likti su dabartine ranka ir užbaigti ėjimą
• DOUBLE: Padvigubinti statymą, paimti tiksliai vieną kortą ir užbaigti ėjimą
• SPLIT: Turėdami dvi vienodos vertės kortas, padalina jas į dvi atskiras rankas
• CASH OUT: Pasiduoti ir susigrąžinti 50% statymo

🛡️ INSURANCE (DRAUDIMAS)
• Siūlomas kai kortų dalintojas rodo Tūzą
• Kainuoja pusę pradinio statymo
• Moka 2:1 jei kortų dalintojas turi Blackjack
• Prarandamas jei kortų dalintojas neturi Blackjack

🎰 KORTŲ DALINTOJO TAISYKLĖS
• Kortų dalintojas privalo imti kortą turėdamas 16 arba mažiau
• Kortų dalintojas privalo likti turėdamas 17 arba daugiau
• Kortų dalintojas atskleidžia uždengtą kortą po visų žaidėjo rankų užbaigimo

💰 LAIMĖJIMO IŠMOKOS
• Blackjack (Tūzas + 10 vertės korta): 3:2 išmoka (pvz., $10 statymas laimi $15)
• Įprastas laimėjimas: 1:1 išmoka (pvz., $10 statymas laimi $10)
• Insurance laimėjimas: 2:1 išmoka (pvz., $5 insurance laimi $10)
• Push (lygiosios): Statymas grąžinamas

🃏 BLACKJACK SCENARIJAI
• Žaidėjo Blackjack vs Kortų dalintojo Blackjack = PUSH (lygiosios)
• Žaidėjo Blackjack vs Kortų dalintojo ne-Blackjack = Žaidėjas laimi 3:2
• Kortų dalintojo Blackjack vs Žaidėjo ne-Blackjack = Kortų dalintojas laimi

💥 BUST (PERŠOKIMAS)
Jei jūsų ranka viršija 21, peršokate ir iškart pralaimite statymą.

🎴 KALADĖ IR RAUDONOJI KORTA
• 6 kaladžių batas (312 kortų iš viso)
• Kai ištraukiama raudonoji korta, dabartinė partija užbaigiama, tada batas maišomas iš naujo
• Kortų skaičius rodomas kairėje ir dešinėje pusėje

✂️ SPLIT TAISYKLĖS
• Galima tik su pradinėmis 2 kortomis
• Kortos turi būti vienodos vertės (pvz., 8-8, K-Q abi leidžiamos kaip 10 vertės)
• Kainuoja tiek pat kiek pradinis statymas
• Kiekviena split ranka žaidžiama atskirai
• Galima naudoti HIT, STAND arba CASH OUT su split rankomis
• Negalima pakartotinai dalinti (re-split)

💵 BALANSAS
Pradinis balansas: $100
Žaidimas baigiasi kai balansas pasiekia mažiau negu $5";

            Label rulesContentLbl = new() { Text = rulesText, Font = new Font("Consolas", 11), ForeColor = Color.White, AutoSize = true, MaximumSize = new Size(880, 0), Location = new Point(10, 10), BackColor = Color.Transparent };
            scrollPanel.Controls.Add(rulesContentLbl);
            rulesPanel.Controls.Add(scrollPanel);

            Button btnClose = new VegasMenuButton(WinGreen) { Text = "CLOSE", Size = new Size(180, 50), Location = new Point(390, 700) };
            btnClose.Click += (s, e) => rulesPanel.Visible = false;
            rulesPanel.Controls.Add(btnClose);

            this.Controls.Add(rulesPanel);
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: RepositionControls
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Perskaičiuoja visų komponentų pozicijas pagal lango dydį.
        /// </summary>
        private void RepositionControls()
        {
            int centerX = this.ClientSize.Width / 2;

            // ═══════════════════════════════════════════════════════════════════
            // 1. ŽINUTĖS (VIRŠUS)
            // ═══════════════════════════════════════════════════════════════════
            lblMessage.AutoSize = false;
            lblMessage.Size = new Size(this.ClientSize.Width - 300, 60);
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            lblMessage.Left = (this.ClientSize.Width - lblMessage.Width) / 2;
            lblMessage.Top = 0;

            lblErrorMsg.AutoSize = true;
            lblErrorMsg.Left = (topPanel.Width - lblErrorMsg.Width) / 2;
            lblErrorMsg.Top = 40;

            btnRules.Left = topPanel.Width - 290; btnRules.BringToFront();
            btnMenu.Left = topPanel.Width - 140; btnMenu.BringToFront();

            // ═══════════════════════════════════════════════════════════════════
            // 2. DEALER (CENTRAS)
            // ═══════════════════════════════════════════════════════════════════
            dealerPanel.Size = new Size(900, 220);
            dealerPanel.Left = centerX - (dealerPanel.Width / 2);
            dealerPanel.Top = 120;

            lblDealerTitle.AutoSize = false;
            lblDealerTitle.Size = new Size(400, 30);
            lblDealerTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblDealerTitle.Left = centerX - (lblDealerTitle.Width / 2);
            lblDealerTitle.Top = 60;
            lblDealerTitle.BringToFront();

            lblDealerValue.AutoSize = false;
            lblDealerValue.Size = new Size(400, 30);
            lblDealerValue.TextAlign = ContentAlignment.MiddleCenter;
            lblDealerValue.Left = centerX - (lblDealerValue.Width / 2);
            lblDealerValue.Top = 90;
            lblDealerValue.BringToFront();

            // ═══════════════════════════════════════════════════════════════════
            // 3. PLAYER (SPLIT ARBA NORMAL)
            // ═══════════════════════════════════════════════════════════════════
            int playerTop = 360;
            int panelHeight = 390;

            if (game.Player.HasSplit)
            {
                int leftCenter = centerX - 250;
                int rightCenter = centerX + 250;

                // Kairė (Main Hand)
                playerPanel.Size = new Size(150, panelHeight);
                playerPanel.Left = leftCenter - (playerPanel.Width / 2);
                playerPanel.Top = playerTop;

                lblPlayerTitle.Text = "═══ MAIN HAND ═══";
                lblPlayerTitle.AutoSize = false;
                lblPlayerTitle.Size = new Size(400, 30);
                lblPlayerTitle.TextAlign = ContentAlignment.MiddleCenter;
                lblPlayerTitle.Left = leftCenter - (lblPlayerTitle.Width / 2);
                lblPlayerTitle.Top = playerTop - 65;
                lblPlayerTitle.BringToFront();

                lblPlayerValue.AutoSize = false;
                lblPlayerValue.Size = new Size(400, 30);
                lblPlayerValue.TextAlign = ContentAlignment.MiddleCenter;
                lblPlayerValue.Left = leftCenter - (lblPlayerValue.Width / 2);
                lblPlayerValue.Top = playerTop - 35;
                lblPlayerValue.BringToFront();

                // Dešinė (Split Hand)
                splitPanel.Visible = true;
                splitPanel.Size = new Size(150, panelHeight);
                splitPanel.Left = rightCenter - (splitPanel.Width / 2);
                splitPanel.Top = playerTop;

                lblSplitTitle.Visible = true;
                lblSplitTitle.AutoSize = false;
                lblSplitTitle.Size = new Size(400, 30);
                lblSplitTitle.TextAlign = ContentAlignment.MiddleCenter;
                lblSplitTitle.Left = rightCenter - (lblSplitTitle.Width / 2);
                lblSplitTitle.Top = playerTop - 65;
                lblSplitTitle.BringToFront();

                lblSplitValue.Visible = true;
                lblSplitValue.AutoSize = false;
                lblSplitValue.Size = new Size(400, 30);
                lblSplitValue.TextAlign = ContentAlignment.MiddleCenter;
                lblSplitValue.Left = rightCenter - (lblSplitValue.Width / 2);
                lblSplitValue.Top = playerTop - 35;
                lblSplitValue.BringToFront();
            }
            else
            {
                // Normal (viena ranka)
                playerPanel.Size = new Size(900, 260);
                playerPanel.Left = centerX - (playerPanel.Width / 2);
                playerPanel.Top = playerTop + 20;

                lblPlayerTitle.Text = "═══ PLAYER ═══";
                lblPlayerTitle.AutoSize = false;
                lblPlayerTitle.Size = new Size(400, 30);
                lblPlayerTitle.TextAlign = ContentAlignment.MiddleCenter;
                lblPlayerTitle.Left = centerX - (lblPlayerTitle.Width / 2);
                lblPlayerTitle.Top = playerTop - 45;
                lblPlayerTitle.BringToFront();

                lblPlayerValue.AutoSize = false;
                lblPlayerValue.Size = new Size(400, 30);
                lblPlayerValue.TextAlign = ContentAlignment.MiddleCenter;
                lblPlayerValue.Left = centerX - (lblPlayerValue.Width / 2);
                lblPlayerValue.Top = playerTop - 15;
                lblPlayerValue.BringToFront();
            }

            // ═══════════════════════════════════════════════════════════════════
            // 4. POPUP LANGAI (CENTRUOTI)
            // ═══════════════════════════════════════════════════════════════════
            insurancePanel.Left = (this.ClientSize.Width - insurancePanel.Width) / 2;
            insurancePanel.Top = (this.ClientSize.Height - insurancePanel.Height) / 2;

            splitConfirmPanel.Left = (this.ClientSize.Width - splitConfirmPanel.Width) / 2;
            splitConfirmPanel.Top = (this.ClientSize.Height - splitConfirmPanel.Height) / 2;

            cuttingCardPanel.Left = (this.ClientSize.Width - cuttingCardPanel.Width) / 2;
            cuttingCardPanel.Top = (this.ClientSize.Height - cuttingCardPanel.Height) / 2;

            rulesPanel.Left = centerX - 480;
            rulesPanel.Top = 50;

            // ═══════════════════════════════════════════════════════════════════
            // 5. CARDS IR SHOE (KAIRĖ/DEŠINĖ)
            // ═══════════════════════════════════════════════════════════════════
            int topLimit = 60;
            int bottomLimit = this.ClientSize.Height - 150;
            int greenCenterY = topLimit + ((bottomLimit - topLimit) / 2);

            // KAIRĖ (CARDS)
            int lineStep = 30;
            int totalCardsHeight = 30 + 15 + (13 * lineStep);
            int startY = greenCenterY - (totalCardsHeight / 2);

            if (lblCardsTitle != null)
            {
                lblCardsTitle.AutoSize = true;
                lblCardsTitle.Left = 20;
                lblCardsTitle.Top = startY;
            }

            Rank[] ranks = [Rank.Ace, Rank.King, Rank.Queen, Rank.Jack, Rank.Ten, Rank.Nine, Rank.Eight, Rank.Seven, Rank.Six, Rank.Five, Rank.Four, Rank.Three, Rank.Two];
            int currentLineY = startY + 45;

            for (int i = 0; i < ranks.Length; i++)
            {
                if (cardCountLabels.TryGetValue(ranks[i], out Label? lbl))
                {
                    lbl.AutoSize = true;
                    lbl.Left = 20;
                    lbl.Top = currentLineY;
                    lbl.BringToFront();
                    currentLineY += lineStep;
                }
            }

            // DEŠINĖ (SHOE)
            int shoeTotalHeight = 300 + 5 + 30;
            int shoeStartY = greenCenterY - (shoeTotalHeight / 2);
            int rightX = this.ClientSize.Width - shoePanel.Width - 30;

            lblShoeTitle.AutoSize = true;
            lblShoeTitle.Left = rightX + (shoePanel.Width - lblShoeTitle.Width) / 2;
            lblShoeTitle.Top = shoeStartY;

            shoePanel.Left = rightX;
            shoePanel.Top = lblShoeTitle.Bottom + 5;

            redCardPanel.Left = rightX - redCardPanel.Width - 10;
            redCardPanel.Top = shoePanel.Top + 10;

            // ═══════════════════════════════════════════════════════════════════
            // 6. ŽETONAI (CENTRUOTI)
            // ═══════════════════════════════════════════════════════════════════
            if (chipButtons.Count > 0 && btnClearBet != null)
            {
                int chipSize = 130;
                int gap = 20;
                int clearGap = 50;
                int totalWidth = (chipButtons.Count * chipSize) + ((chipButtons.Count - 1) * gap) + clearGap + btnClearBet.Width;
                int currentX = (this.ClientSize.Width - totalWidth) / 2;
                int topY = 10;

                foreach (var btn in chipButtons)
                {
                    btn.Location = new Point(currentX, topY);
                    currentX += chipSize + gap;
                }
                currentX = currentX - gap + clearGap;
                int clearY = topY + (chipSize - btnClearBet.Height) / 2;
                btnClearBet.Location = new Point(currentX, clearY);
            }

            // ═══════════════════════════════════════════════════════════════════
            // 7. ACTION MYGTUKAI (CENTRUOTI)
            // ═══════════════════════════════════════════════════════════════════
            var visibleBtns = new List<Button>();
            foreach (Control c in actionPanel.Controls)
            {
                if (c is Button b && b.Visible) visibleBtns.Add(b);
            }

            if (visibleBtns.Count > 0)
            {
                int btnGap = 20;
                int totalBtnWidth = visibleBtns.Sum(b => b.Width) + (btnGap * (visibleBtns.Count - 1));
                int btnStartX = (this.ClientSize.Width - totalBtnWidth) / 2;
                int btnY = (actionPanel.Height - visibleBtns[0].Height) / 2;

                foreach (var b in visibleBtns)
                {
                    b.Location = new Point(btnStartX, btnY);
                    btnStartX += b.Width + btnGap;
                }
            }

            // ═══════════════════════════════════════════════════════════════════
            // 8. POPUP PANELIŲ Z-ORDER
            // Užtikrina, kad popup langai visada būtų virš kitų elementų.
            // ═══════════════════════════════════════════════════════════════════
            if (insurancePanel.Visible) insurancePanel.BringToFront();
            if (splitConfirmPanel.Visible) splitConfirmPanel.BringToFront();
            if (cuttingCardPanel.Visible) cuttingCardPanel.BringToFront();
            if (rulesPanel.Visible) rulesPanel.BringToFront();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: OnChipClick
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Apdoroja žetono paspaudimą.
        /// </summary>
        private void OnChipClick(int value)
        {
            if (game.State != GameState.Betting) return;
            if (pendingBet + value > game.Player.Balance)
            {
                lblMessage.Text = "INSUFFICIENT BALANCE";
                return;
            }
            pendingBet += value;
            UpdateUI();
        }
    }
}
