// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                        GAMEFORM.LOGIC.CS                                  ║
// ║                     Žaidimo logikos event handlers                        ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Šis partial failas saugo visą žaidimo logikos kodą:
//   - Mygtukų event handlers (Deal, Hit, Stand, Double, Split, CashOut)
//   - Insurance logika
//   - Dalintojo ėjimo logika
//   - UI atnaujinimo metodai
//
// ═══════════════════════════════════════════════════════════════════════════════

using System.Drawing;
using System.Windows.Forms;
using Blackjack.Controls;
using Blackjack.Core;

namespace Blackjack.UI
{
    // ═══════════════════════════════════════════════════════════════════════════
    // PARTIAL KLASĖ: GAMEFORM - ŽAIDIMO LOGIKA
    // ═══════════════════════════════════════════════════════════════════════════

    public partial class GameForm
    {
        // ───────────────────────────────────────────────────────────────────────
        // METODAS: BtnDeal_Click
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// DEAL mygtuko paspaudimas - pradeda kortų dalinimą.
        /// </summary>
        private async void BtnDeal_Click(object? sender, EventArgs e)
        {
            if (isAnimating) return;

            // ───────────────────────────────────────────────────────────────────
            // PATIKRINIMAI
            // ───────────────────────────────────────────────────────────────────
            if (pendingBet == 0)
            {
                lblMessage.Text = "PLACE A BET FIRST";
                return;
            }

            if (pendingBet > game.Player.Balance)
            {
                lblMessage.Text = "INSUFFICIENT BALANCE";
                return;
            }

            if (!game.PlaceBet(pendingBet))
            {
                lblMessage.Text = "INVALID BET ERROR";
                return;
            }

            // ───────────────────────────────────────────────────────────────────
            // PRADEDAME ŽAIDIMĄ
            // ───────────────────────────────────────────────────────────────────
            ClearTable();
            isAnimating = true;
            HideError();
            UpdateUI();
            game.Deal();

            // ───────────────────────────────────────────────────────────────────
            // ANIMACIJOS (4 KORTOS)
            // ───────────────────────────────────────────────────────────────────
            await Task.Delay(500);
            game.Player.Hand.AddCard(game.Shoe.DrawCard());


            UpdateShoeDisplay();
            UpdateCardCountDisplay();
            await CheckForCuttingCard();
            DrawNCards(playerPanel, game.Player.Hand, 1);

            await Task.Delay(500);
            // Dealerio pirma korta
            game.Dealer.Hand.AddCard(game.Shoe.DrawCard());
            // Visada ace dealerio, testavimui
            //game.Dealer.Hand.AddCard(new Card(Suit.Spades, Rank.Ace));
            UpdateShoeDisplay();
            UpdateCardCountDisplay();
            await CheckForCuttingCard();
            DrawNCards(dealerPanel, game.Dealer.Hand, 1);

            await Task.Delay(500);
            // Split Testavimas ------------------------------
            //var firstCard = game.Player.Hand.Cards[0];
            //game.Player.Hand.AddCard(new Card(firstCard.Suit, firstCard.Rank));
            // Normali funkcija
            game.Player.Hand.AddCard(game.Shoe.DrawCard());
            // -----------------------------------------------
            UpdateShoeDisplay();
            UpdateCardCountDisplay();
            await CheckForCuttingCard();
            DrawNCards(playerPanel, game.Player.Hand, 2);

            await Task.Delay(500);
            var holeCard = game.Shoe.DrawCard();
            game.Dealer.Hand.AddCard(new Card(holeCard.Suit, holeCard.Rank, true));
            UpdateShoeDisplay();
            UpdateCardCountDisplay();
            await CheckForCuttingCard();
            DrawNCards(dealerPanel, game.Dealer.Hand, 2);

            game.FinalizeDeal();
            isAnimating = false;

            if (game.State == GameState.InsuranceOffered) ShowInsurancePanel();
            UpdateUI();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: HandleHit
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Apdoroja HIT veiksmą - žaidėjas ima kortą.
        /// </summary>
        private async Task HandleHit()
        {
            if (isAnimating) return;
            isAnimating = true;

            game.Hit();
            await CheckForCuttingCard();
            await Task.Delay(600);

            if (game.Player.HasSplit)
            {
                DrawSplitCards(playerPanel, game.Player.Hand, splitPanel, game.Player.SplitHand!);
            }
            else
            {
                DrawOverlappingCards(playerPanel, game.Player.Hand);
            }

            UpdateShoeDisplay();
            UpdateCardCountDisplay();
            UpdateUI();

            if (game.State == GameState.DealerTurn || game.State == GameState.RoundEnd)
                await HandleDealerTurn();

            await Task.Delay(500);
            isAnimating = false;
            UpdateUI();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: HandleStand
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Apdoroja STAND veiksmą - žaidėjas pasilieka.
        /// </summary>
        private async Task HandleStand()
        {
            if (isAnimating) return;
            isAnimating = true;

            game.Stand();

            if (game.Player.HasSplit && game.Player.ActiveHandIndex == 0 && game.State == GameState.PlayerTurn)
            {
                lblMessage.Text = "PLAYING SPLIT HAND";
                UpdateUI();
                await Task.Delay(800);
                isAnimating = false;
                UpdateUI();
                return;
            }

            UpdateUI();

            if (game.State == GameState.DealerTurn || game.State == GameState.RoundEnd)
                await HandleDealerTurnFull();

            await Task.Delay(500);
            isAnimating = false;
            UpdateUI();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: HandleDouble
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Apdoroja DOUBLE veiksmą - dvigubina statymą.
        /// </summary>
        private async Task HandleDouble()
        {
            if (isAnimating) return;
            isAnimating = true;

            game.Double();
            UpdateShoeDisplay();
            UpdateCardCountDisplay();
            await CheckForCuttingCard();
            await Task.Delay(700);

            if (game.Player.HasSplit)
            {
                DrawSplitCards(playerPanel, game.Player.Hand, splitPanel, game.Player.SplitHand!);
            }
            else
            {
                DrawOverlappingCards(playerPanel, game.Player.Hand);
            }

            UpdateUI();
            await Task.Delay(800);

            if (game.State == GameState.DealerTurn || game.State == GameState.RoundEnd)
                await HandleDealerTurn();

            await Task.Delay(500);
            isAnimating = false;
            UpdateUI();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: HandleSplit
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Apdoroja SPLIT veiksmą - rodo patvirtinimo dialogą.
        /// </summary>
        private void HandleSplit()
        {
            if (isAnimating) return;

            decimal splitCost = game.Player.CurrentBet;

            lblSplitInfo.Text =
                $"Split your hand?\n" +
                $"Current bet: ${game.Player.CurrentBet} | Additional: ${splitCost} | Total: ${splitCost * 2}\n" +
                $"Your balance: ${game.Player.Balance}\n\n" +
                $"Split rules:\n" +
                $"• Creates 2 separate hands\n" +
                $"• Each hand plays independently\n" +
                $"• Requires equal bet on both hands";

            btnSplitYes.Enabled = splitCost <= game.Player.Balance;
            splitConfirmPanel.Visible = true;
            splitConfirmPanel.BringToFront();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: HandleSplitConfirmed
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Apdoroja patvirtintą SPLIT veiksmą.
        /// </summary>
        private async Task HandleSplitConfirmed()
        {
            splitConfirmPanel.Visible = false;
            isAnimating = true;

            game.Split();
            UpdateShoeDisplay();
            UpdateCardCountDisplay();
            await CheckForCuttingCard();

            lblSplitTitle.Visible = true;
            lblSplitValue.Visible = true;
            splitPanel.Visible = true;
            splitPanel.BringToFront();

            RepositionControls();

            await Task.Delay(400);
            DrawSplitCards(playerPanel, game.Player.Hand, splitPanel, game.Player.SplitHand!);

            lblMessage.Text = "PLAYING FIRST HAND";
            UpdateUI();
            await Task.Delay(300);
            isAnimating = false;
            UpdateUI();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: HandleCashOut
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Apdoroja CASH OUT veiksmą - žaidėjas pasiduoda.
        /// </summary>
        private async Task HandleCashOut()
        {
            if (isAnimating) return;
            isAnimating = true;

            game.CashOut();
            game.Dealer.RevealHoleCard();
            DrawOverlappingCards(dealerPanel, game.Dealer.Hand);

            if (game.Player.HasSplit && game.Player.ActiveHandIndex == 1 && game.State == GameState.PlayerTurn)
            {
                lblMessage.Text = game.Message.ToUpperInvariant();
                UpdateUI();
                await Task.Delay(1000);
                isAnimating = false;
                UpdateUI();
                return;
            }

            if (game.State == GameState.DealerTurn)
            {
                UpdateUI();
                await Task.Delay(800);
                await HandleDealerTurnFull();
            }
            else if (game.State == GameState.RoundEnd)
            {
                UpdateUI();
                await Task.Delay(1500);
            }

            isAnimating = false;
            UpdateUI();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: BtnInsYes_Click
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// YES mygtuko paspaudimas insurance popup lange.
        /// </summary>
        private async void BtnInsYes_Click(object? sender, EventArgs e)
        {
            insurancePanel.Visible = false;
            game.TakeInsurance();

            lblMessage.Text = "INSURANCE TAKEN";
            UpdateUI();
            await Task.Delay(1000);

            DrawOverlappingCards(dealerPanel, game.Dealer.Hand);
            lblMessage.Text = game.Dealer.Hand.IsBlackjack()
                ? "DEALER BLACKJACK - INSURANCE PAYS 2:1"
                : "NO BLACKJACK - INSURANCE LOST";

            UpdateUI();
            await Task.Delay(1000);
            UpdateUI();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: BtnInsNo_Click
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// NO mygtuko paspaudimas insurance popup lange.
        /// </summary>
        private async void BtnInsNo_Click(object? sender, EventArgs e)
        {
            insurancePanel.Visible = false;
            game.DeclineInsurance();

            lblMessage.Text = "INSURANCE DECLINED";
            UpdateUI();
            await Task.Delay(800);

            if (game.Dealer.Hand.IsBlackjack())
            {
                DrawOverlappingCards(dealerPanel, game.Dealer.Hand);
                lblMessage.Text = "DEALER BLACKJACK - YOU LOSE";
                UpdateUI();
                await Task.Delay(1000);
            }
            else
            {
                lblMessage.Text = "NO BLACKJACK - CONTINUE";
                UpdateUI();
                await Task.Delay(800);
            }

            UpdateUI();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: HandleInsuranceYes
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Apdoroja insurance priėmimą.
        /// </summary>
        private async Task HandleInsuranceYes()
        {
            insurancePanel.Visible = false;
            game.TakeInsurance();

            lblMessage.Text = "INSURANCE TAKEN";
            UpdateUI();
            await Task.Delay(1000);

            DrawOverlappingCards(dealerPanel, game.Dealer.Hand);
            lblMessage.Text = game.Dealer.Hand.IsBlackjack()
                ? "DEALER BLACKJACK - INSURANCE PAYS 2:1"
                : "NO BLACKJACK - INSURANCE LOST";

            UpdateUI();
            await Task.Delay(1000);
            UpdateUI();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: HandleInsuranceNo
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Apdoroja insurance atsisakymą.
        /// </summary>
        private async Task HandleInsuranceNo()
        {
            insurancePanel.Visible = false;
            game.DeclineInsurance();

            lblMessage.Text = "INSURANCE DECLINED";
            UpdateUI();
            await Task.Delay(800);

            if (game.Dealer.Hand.IsBlackjack())
            {
                DrawOverlappingCards(dealerPanel, game.Dealer.Hand);
                lblMessage.Text = "DEALER BLACKJACK - YOU LOSE";
                UpdateUI();
                await Task.Delay(1000);
            }
            else
            {
                lblMessage.Text = "NO BLACKJACK - CONTINUE";
                UpdateUI();
                await Task.Delay(800);
            }

            UpdateUI();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: HandleDealerTurn
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Apdoroja dalintojo ėjimą (po hit/double).
        /// </summary>
        private async Task HandleDealerTurn()
        {
            DrawOverlappingCards(dealerPanel, game.Dealer.Hand);
            UpdateDealerValueUI();
            await Task.Delay(1400);

            bool anyHandActive = !game.Player.Hand.IsBust() ||
                (game.Player.HasSplit && game.Player.SplitHand != null && !game.Player.SplitHand.IsBust());

            if (anyHandActive && game.State == GameState.DealerTurn)
            {
                while (game.Dealer.ShouldDraw())
                {
                    await Task.Delay(1200);
                    game.Dealer.Hand.AddCard(game.Shoe.DrawCard());
                    UpdateCardCountDisplay();
                    await CheckForCuttingCard();
                    DrawOverlappingCards(dealerPanel, game.Dealer.Hand);
                    UpdateDealerValueUI();
                    await Task.Delay(1000);

                    if (game.Dealer.Hand.IsBust())
                    {
                        lblMessage.Text = "DEALER BUST!";
                        UpdateUI();
                        await Task.Delay(800);
                        break;
                    }
                }

                game.DetermineWinner();
                UpdateUI();
                await Task.Delay(750);
            }
            else if (game.State == GameState.RoundEnd)
            {
                await Task.Delay(500);
            }
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: HandleDealerTurnFull
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Apdoroja pilną dalintojo ėjimą (po stand).
        /// </summary>
        private async Task HandleDealerTurnFull()
        {
            DrawOverlappingCards(dealerPanel, game.Dealer.Hand);
            UpdateDealerValueUI();
            await Task.Delay(1400);

            while (game.Dealer.ShouldDraw())
            {
                await Task.Delay(1200);
                game.Dealer.Hand.AddCard(game.Shoe.DrawCard());
                UpdateCardCountDisplay();
                await CheckForCuttingCard();
                DrawOverlappingCards(dealerPanel, game.Dealer.Hand);
                UpdateDealerValueUI();
                await Task.Delay(1000);

                if (game.Dealer.Hand.IsBust())
                {
                    lblMessage.Text = "DEALER BUST!";
                    UpdateUI();
                    await Task.Delay(800);
                    break;
                }
            }

            game.DetermineWinner();
            UpdateUI();
            await Task.Delay(750);
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: UpdateDealerValueUI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Atnaujina dalintojo vertės rodymą.
        /// </summary>
        private void UpdateDealerValueUI()
        {
            int val = game.Dealer.Hand.GetValue();
            string txt = game.Dealer.Hand.IsBlackjack() ? "BLACKJACK" : val.ToString(System.Globalization.CultureInfo.InvariantCulture);
            lblDealerValue.Text = $"Value: {txt}";
            lblMessage.Text = $"DEALER: {txt}";
            UpdateUI();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: CheckForCuttingCard
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Tikrina ar pasiekta cutting card ir rodo popup.
        /// </summary>
        private async Task CheckForCuttingCard()
        {
            game.CheckCuttingCard();
            if (game.CuttingCardJustReached)
            {
                UpdateUI();
                cuttingCardPanel.Visible = true;
                cuttingCardPanel.BringToFront();

                while (cuttingCardPanel.Visible)
                {
                    await Task.Delay(50);
                    Application.DoEvents();
                }

                game.AcknowledgeCuttingCard();
            }
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: ShowInsurancePanel
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Rodo insurance popup.
        /// </summary>
        private void ShowInsurancePanel()
        {
            decimal cost = game.Player.CurrentBet / 2;
            lblInsuranceInfo.Text = $"Dealer shows ACE!\n\nInsurance costs: ${cost}\n\nPays 2:1 if dealer has Blackjack\n\nYour balance: ${game.Player.Balance}";
            btnInsYes.Enabled = cost <= game.Player.Balance;
            insurancePanel.Visible = true;
            insurancePanel.BringToFront();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: ClearTable
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Išvalo stalą naujam raundui.
        /// </summary>
        private void ClearTable()
        {
            dealerPanel.Controls.Clear();
            playerPanel.Controls.Clear();
            splitPanel.Controls.Clear();
            lblDealerValue.Text = "";
            lblPlayerValue.Text = "";
            lblSplitValue.Text = "";
            lblSplitTitle.Visible = false;
            lblSplitValue.Visible = false;
            splitPanel.Visible = false;
            cuttingCardPanel.Visible = false;
            RepositionControls();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: ShowError / HideError
        // ───────────────────────────────────────────────────────────────────────

        private void ShowError(string msg)
        {
            lblErrorMsg.Text = msg;
            lblErrorMsg.Visible = true;
            lblErrorMsg.Left = (topPanel.Width - lblErrorMsg.Width) / 2;
        }

        private void HideError() => lblErrorMsg.Visible = false;

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: UpdateShoeDisplay
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Atnaujina shoe panelės rodymą.
        /// </summary>
        private void UpdateShoeDisplay()
        {
            shoePanel.CardsRemaining = game.Shoe.CardsRemaining;
            shoePanel.TotalCards = game.Shoe.TotalCards;
            shoePanel.CuttingCardPosition = game.Shoe.CuttingCardPosition;
            shoePanel.CuttingCardInShoe = !game.Shoe.CuttingCardReached;
            shoePanel.CuttingCardVisible = game.Shoe.CuttingCardVisible;
            shoePanel.Invalidate();
            redCardPanel.Visible = game.Shoe.CuttingCardVisible;
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: UpdateCardCountDisplay
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Atnaujina kortų skaičiuoklio rodymą.
        /// </summary>
        private void UpdateCardCountDisplay()
        {
            var cardCounts = game.Shoe.GetCardCounts();
            foreach (var kvp in cardCounts)
            {
                if (cardCountLabels.TryGetValue(kvp.Key, out Label? lbl))
                {
                    Rank rank = kvp.Key;
                    string rankText = rank == Rank.Ace ? "A" :
                                     rank <= Rank.Ten && rank >= Rank.Two ? ((int)rank).ToString(System.Globalization.CultureInfo.InvariantCulture) :
                                     rank.ToString()[..1];
                    if (rank == Rank.Ten) rankText = "10";
                    lbl.Text = $"{rankText}: {kvp.Value}/24";
                }
            }
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: UpdateUI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Atnaujina visą UI pagal dabartinę žaidimo būseną.
        /// </summary>
        /// <remarks>
        /// Šis metodas yra pagrindinis UI atnaujinimo taškas.
        /// Jis atnaujina:
        /// - Balanso rodymą
        /// - Pranešimų tekstą
        /// - Kortų vertes (dealer, player, split)
        /// - Mygtukų matomumą pagal žaidimo būseną
        /// - Žetonų ir veiksmų mygtukų pozicijas
        /// 
        /// Kviečiamas po kiekvieno žaidimo veiksmo.
        /// </remarks>
        private void UpdateUI()
        {
            lblBalance.Text = $"BALANCE: ${game.Player.Balance}";
            UpdateShoeDisplay();

            // Pranešimai
            if (game.State == GameState.Betting && pendingBet > 0)
                lblMessage.Text = $"BET: ${pendingBet} - CLICK DEAL";
            else if (game.Player.CurrentBet > 0 && !lblMessage.Text.Contains("BUST") &&
                    !lblMessage.Text.Contains("BLACKJACK") && !lblMessage.Text.Contains("INSURANCE"))
                lblMessage.Text = $"{game.Message.ToUpperInvariant()} | BET: ${game.Player.CurrentBet}";
            else if (!lblMessage.Text.Contains("BUST") && !lblMessage.Text.Contains("BLACKJACK") &&
                    !lblMessage.Text.Contains("INSURANCE") && !lblMessage.Text.Contains("PLAYING"))
                lblMessage.Text = game.Message.ToUpperInvariant();

            // Vertės
            if (game.State == GameState.Betting)
            {
                lblDealerValue.Text = "";
                lblPlayerValue.Text = "";
            }
            else
            {
                lblDealerValue.Text = game.Dealer.Hand.IsBlackjack()
                    ? "Value: BLACKJACK"
                    : $"Value: {game.Dealer.Hand.GetValue()}";
                lblPlayerValue.Text = game.Player.Hand.IsBlackjack()
                    ? "Value: BLACKJACK"
                    : $"Value: {game.Player.Hand.GetValue()}" + (game.Player.Hand.IsSoft() ? " (Soft)" : "");
            }

            // Split vertė
            if (game.Player.HasSplit && game.Player.SplitHand != null)
            {
                lblSplitTitle.Visible = true;
                lblSplitValue.Visible = true;
                splitPanel.Visible = true;
                lblSplitValue.Text = game.Player.SplitHand.IsBlackjack()
                    ? "Value: BLACKJACK"
                    : $"Value: {game.Player.SplitHand.GetValue()}" + (game.Player.SplitHand.IsSoft() ? " (Soft)" : "");
            }

            // Mygtukų matomumas
            bool isBetting = game.State == GameState.Betting;
            bool isPlayerTurn = game.State == GameState.PlayerTurn;
            bool isRoundEnd = game.State == GameState.RoundEnd;

            foreach (var btn in chipButtons) btn.Visible = isBetting && !isAnimating;
            btnClearBet.Visible = isBetting && !isAnimating;
            btnDeal.Visible = isBetting && pendingBet > 0 && !isAnimating;

            var activeHand = game.Player.GetActiveHand();
            bool canHit = !activeHand.IsBlackjack() && activeHand.GetValue() < 21;

            btnHit.Visible = isPlayerTurn && !isAnimating && canHit;
            btnStand.Visible = isPlayerTurn && !isAnimating;
            btnDouble.Visible = isPlayerTurn && !isAnimating && !game.Player.HasSplit &&
                               activeHand.CardCount == 2 && game.Player.CurrentBet <= game.Player.Balance && canHit;
            btnSplit.Visible = isPlayerTurn && !isAnimating && game.Player.Hand.CanSplit() &&
                              !game.Player.HasSplit && game.Player.CurrentBet <= game.Player.Balance;
            btnCashOut.Visible = isPlayerTurn && game.CashOutAvailable && !isAnimating;
            btnNewRound.Visible = isRoundEnd && !isAnimating;

            // Game Over tikrinimas
            if (game.Player.Balance < 5 && pendingBet == 0 && (isRoundEnd || isBetting) && !isAnimating)
                ShowGameOver();

            // Perpozicionuojam mygtukus
            RepositionControls();
        }

        // ───────────────────────────────────────────────────────────────────────
        // METODAS: ShowGameOver
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Rodo Game Over ekraną.
        /// </summary>
        private void ShowGameOver()
        {
            // Paslėpti visus žaidimo elementus
            lblDealerTitle.Visible = false;
            lblDealerValue.Visible = false;
            lblPlayerTitle.Visible = false;
            lblPlayerValue.Visible = false;
            lblSplitTitle.Visible = false;
            lblSplitValue.Visible = false;
            lblCardsTitle.Visible = false;
            lblShoeTitle.Visible = false;
            dealerPanel.Visible = false;
            playerPanel.Visible = false;
            splitPanel.Visible = false;
            foreach (var lbl in cardCountLabels.Values) lbl.Visible = false;

            // Tamsus fonas
            Panel overlay = new()
            {
                Size = this.ClientSize,
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(220, 0, 0, 0)
            };

            // Pranešimo langas
            Panel msgPanel = new()
            {
                Size = new Size(450, 280),
                BackColor = PanelDark
            };
            msgPanel.Paint += PopupPanel_Paint;
            msgPanel.Location = new Point((this.ClientSize.Width - msgPanel.Width) / 2,
                                          (this.ClientSize.Height - msgPanel.Height) / 2);

            // GAME OVER tekstas
            Label gameOverLbl = new()
            {
                Text = "GAME OVER",
                Font = new Font("Georgia", 36, FontStyle.Bold),
                ForeColor = RedColor,
                AutoSize = true,
                BackColor = Color.Transparent
            };
            msgPanel.Controls.Add(gameOverLbl);
            gameOverLbl.Left = (msgPanel.Width - gameOverLbl.Width) / 2;
            gameOverLbl.Top = 35;

            // Priežastis
            Label messageLbl = new()
            {
                Text = "You ran out of chips!",
                Font = new Font("Georgia", 14),
                ForeColor = Color.LightGray,
                AutoSize = true,
                BackColor = Color.Transparent
            };
            msgPanel.Controls.Add(messageLbl);
            messageLbl.Left = (msgPanel.Width - messageLbl.Width) / 2;
            messageLbl.Top = 110;

            // EXIT mygtukas
            Button btnExit = new VegasMenuButton(RedColor)
            {
                Text = "EXIT GAME",
                Size = new Size(180, 60),
                Location = new Point((msgPanel.Width - 180) / 2, 190)
            };
            btnExit.Click += (s, e) => Application.Exit();
            msgPanel.Controls.Add(btnExit);

            overlay.Controls.Add(msgPanel);
            this.Controls.Add(overlay);
            overlay.BringToFront();
        }
    }
}
