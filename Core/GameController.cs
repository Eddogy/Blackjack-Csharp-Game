// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                         GAMECONTROLLER.CS                                 ║
// ║                     Pagrindinis žaidimo valdiklis                         ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Ši klasė yra pagrindinis žaidimo koordinatorius. Ji valdo:
//   - Žaidimo būsenas (betting, dealing, player turn, dealer turn, round end)
//   - Statymų logiką
//   - Kortų dalinimą
//   - Insurance mechaniką
//   - Laimėtojo nustatymą ir išmokas
//
// ŽAIDIMO TAISYKLĖS:
//   - Blackjack išmoka: 3:2 (statymas × 2.5)
//   - Insurance išmoka: 2:1 (insurance × 3)
//   - No peek on 10-value upcard (dalintojas netikrina blackjack)
//   - Cash out: 50% statymo grąžinimas
//
// SUSIJĘ FAILAI:
//   - Shoe.cs (kortų batas)
//   - Player.cs (žaidėjas)
//   - Dealer.cs (dalintojas)
//   - Constants/GameSettings.cs (išmokų konstantos)
//
// ═══════════════════════════════════════════════════════════════════════════════

using Blackjack.Constants;

namespace Blackjack.Core
{
    // ═══════════════════════════════════════════════════════════════════════════
    // ENUM: GAMESTATE (ŽAIDIMO BŪSENA)
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Žaidimo būsenų enum - apibrėžia galimas žaidimo fazes.
    /// </summary>
    /// <remarks>
    /// BŪSENŲ SEKA:
    /// Betting → Dealing → [InsuranceOffered] → PlayerTurn → DealerTurn → RoundEnd
    /// 
    /// InsuranceOffered būsena atsiranda tik kai dalintojo atvira korta yra Ace.
    /// </remarks>
    public enum GameState
    {
        /// <summary>Laukiama statymo - žaidėjas renkasi žetonus</summary>
        Betting,

        /// <summary>Dalinamos kortos - animacijos fazė</summary>
        Dealing,

        /// <summary>Siūlomas draudimas - dalintojo atvira korta yra Ace</summary>
        InsuranceOffered,

        /// <summary>Žaidėjo ėjimas - hit, stand, double, split, cash out</summary>
        PlayerTurn,

        /// <summary>Dalintojo ėjimas - automatinis kortų traukimas</summary>
        DealerTurn,

        /// <summary>Raundas baigtas - rodomas rezultatas</summary>
        RoundEnd
    }

    // ═══════════════════════════════════════════════════════════════════════════
    // KLASĖ: GAMECONTROLLER (ŽAIDIMO VALDIKLIS)
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Pagrindinis žaidimo valdiklis - koordinuoja visą žaidimo logiką.
    /// </summary>
    /// <remarks>
    /// ATSAKOMYBĖS:
    /// 1. Valdo žaidimo būseną (State)
    /// 2. Koordinuoja Shoe, Player, Dealer objektus
    /// 3. Apdoroja žaidėjo veiksmus
    /// 4. Skaičiuoja išmokas
    /// 5. Valdo cutting card logiką
    /// 
    /// UI SĄVEIKA:
    /// GameForm naudoja šią klasę žaidimo logikai, o pati rūpinasi
    /// vaizdavimu ir animacijomis.
    /// </remarks>
    public class GameController
    {
        // ───────────────────────────────────────────────────────────────────────
        // SAVYBĖS: ŽAIDIMO KOMPONENTAI
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Kortų batas (6 kaladės, 312 kortos).
        /// </summary>
        public Shoe Shoe { get; private set; }

        /// <summary>
        /// Žaidėjas su balansu ir rankomis.
        /// </summary>
        public Player Player { get; private set; }

        /// <summary>
        /// Dalintojas su AI logika.
        /// </summary>
        public Dealer Dealer { get; private set; }

        // ───────────────────────────────────────────────────────────────────────
        // SAVYBĖS: ŽAIDIMO BŪSENA
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Dabartinė žaidimo būsena.
        /// </summary>
        public GameState State { get; private set; }

        /// <summary>
        /// Ar žaidėjas pasiėmė insurance šiame raunde.
        /// </summary>
        public bool InsuranceTaken { get; private set; }

        /// <summary>
        /// Ar galimas Cash Out veiksmas.
        /// Cash out galimas tik po hit veiksmo (ne pradinėse kortose).
        /// </summary>
        public bool CashOutAvailable { get; private set; }

        /// <summary>
        /// Pranešimas UI rodymui.
        /// </summary>
        public string Message { get; private set; }

        /// <summary>
        /// Ar ką tik pasiekta cutting card.
        /// UI naudoja šią vėliavėlę rodyti cutting card popup.
        /// </summary>
        public bool CuttingCardJustReached { get; private set; }

        /// <summary>
        /// Ar reikia maišyti batą prieš kitą raundą.
        /// </summary>
        public bool NeedsShuffle { get; private set; }

        // ───────────────────────────────────────────────────────────────────────
        // KONSTRUKTORIUS
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Sukuria naują žaidimo valdiklį su pradinėmis reikšmėmis.
        /// </summary>
        /// <remarks>
        /// KONFIGŪRACIJA:
        /// - Batas: 6 kaladės (Shoe)
        /// - Pradinis balansas: pagal GameSettings.STARTING_BALANCE
        /// - Pradinė būsena: Betting
        /// </remarks>
        public GameController()
        {
            Shoe = new Shoe(GameSettings.DECK_COUNT);
            Player = new Player(GameSettings.STARTING_BALANCE);
            Dealer = new Dealer();
            State = GameState.Betting;
            Message = "Place your bet";
        }

        // ═══════════════════════════════════════════════════════════════════════
        // METODAI: CUTTING CARD VALDYMAS
        // ═══════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Patvirtina kad cutting card pranešimas pamatytas.
        /// </summary>
        /// <remarks>
        /// Kviečiama iš UI kai žaidėjas paspaudžia OK cutting card popup.
        /// </remarks>
        public void AcknowledgeCuttingCard()
        {
            CuttingCardJustReached = false;
        }

        /// <summary>
        /// Tikrina ar pasiekta cutting card ir nustato atitinkamas vėliavėles.
        /// </summary>
        /// <remarks>
        /// Kviečiama po kiekvienos ištrauktos kortos.
        /// </remarks>
        public void CheckCuttingCard()
        {
            if (Shoe.CuttingCardReached && !CuttingCardJustReached && !NeedsShuffle)
            {
                CuttingCardJustReached = true;
                NeedsShuffle = true;
            }
        }

        // ═══════════════════════════════════════════════════════════════════════
        // METODAI: STATYMO FAZĖ
        // ═══════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Padeda statymą žaidimui.
        /// </summary>
        /// <param name="amount">Statymo suma</param>
        /// <returns>true jei statymas sėkmingas, false jei ne</returns>
        /// <remarks>
        /// TIKRINAMOS SĄLYGOS:
        /// - Būsena turi būti Betting
        /// - Suma turi būti teigiama
        /// - Suma neviršija balanso
        /// </remarks>
        public bool PlaceBet(decimal amount)
        {
            if (State != GameState.Betting) return false;
            if (amount <= 0 || amount > Player.Balance) return false;

            try
            {
                Player.PlaceBet(amount);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ═══════════════════════════════════════════════════════════════════════
        // METODAI: DALINIMO FAZĖ
        // ═══════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Pradeda kortų dalinimą - paruošia žaidimą animacijai.
        /// </summary>
        /// <remarks>
        /// PASTABA: Šis metodas tik paruošia būseną.
        /// Kortos realiai išdalinamos UI animacijos metu (GameForm).
        /// </remarks>
        public void Deal()
        {
            if (State != GameState.Betting) return;
            if (Player.CurrentBet <= 0) return;

            // Išvalome ankstesnes rankas
            Player.ClearHands();
            Dealer.ClearHand();

            State = GameState.Dealing;
            CashOutAvailable = true;
        }

        /// <summary>
        /// Užbaigia dalinimą - tikrina insurance ir blackjack.
        /// </summary>
        /// <remarks>
        /// LOGIKOS SEKA:
        /// 1. Jei dalintojas turi Ace upcard → siūlomas insurance
        /// 2. Jei žaidėjas turi blackjack ir dalintojas NETURI Ace →
        ///    žaidėjas laimi iškart (no peek on 10-value cards)
        /// 
        /// NO PEEK TAISYKLĖ:
        /// Kai dalintojo atvira korta yra 10-vertės (10, J, Q, K),
        /// dalintojas NETIKRINA ar turi blackjack. Tai reiškia, kad
        /// žaidėjas gali prarasti double/split statymus prieš dalintojo
        /// blackjack.
        /// </remarks>
        public void FinalizeDeal()
        {
            // ───────────────────────────────────────────────────────────────────
            // ŽINGSNIS 1: Tikrinti ar siūlyti insurance
            // ───────────────────────────────────────────────────────────────────
            if (Dealer.HasAceUpCard())
            {
                State = GameState.InsuranceOffered;
                Message = "Dealer has Ace. Insurance?";
            }
            else
            {
                State = GameState.PlayerTurn;
                Message = "Your turn";
            }

            // ───────────────────────────────────────────────────────────────────
            // ŽINGSNIS 2: Tikrinti žaidėjo blackjack
            // ───────────────────────────────────────────────────────────────────
            if (Player.Hand.IsBlackjack() && Dealer.HasAceUpCard())
            {
                // Žaidėjas turi blackjack, dalintojas turi ACE
                // Tikrinsim po insurance sprendimo
            }
            else if (Player.Hand.IsBlackjack())
            {
                // Žaidėjo blackjack, dalintojas NETURI ACE upcard
                // Dalintojas NEGALI turėti blackjack (no peek on 10-value!)
                Player.Balance += Player.CurrentBet * GameSettings.BLACKJACK_PAYOUT;
                EndRound("Blackjack! You win!");
            }
            // NETIKRINAM dalintojo blackjack čia jei dalintojo upcard yra 10-vertės!
        }

        // ═══════════════════════════════════════════════════════════════════════
        // METODAI: INSURANCE (DRAUDIMAS)
        // ═══════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Žaidėjas pasiima insurance statymą.
        /// </summary>
        /// <remarks>
        /// INSURANCE MECHANIKA:
        /// - Kaina: pusė pradinio statymo
        /// - Išmoka: 2:1 jei dalintojas turi blackjack
        /// - Jei dalintojas neturi blackjack: insurance praranda
        /// 
        /// LOGIKA:
        /// 1. Nurašoma insurance suma
        /// 2. Atskleidžiama dalintojo hole card
        /// 3. Jei blackjack: insurance moka 2:1
        /// 4. Jei ne blackjack: tęsiame žaidimą (hole card vėl paslepiama)
        /// </remarks>
        public void TakeInsurance()
        {
            if (State != GameState.InsuranceOffered) return;

            // Insurance kaina = pusė statymo (apvalinama)
            decimal insuranceCost = Math.Round(Player.CurrentBet / 2, 0, MidpointRounding.AwayFromZero);
            if (insuranceCost > Player.Balance) return;

            Player.Balance -= insuranceCost;
            InsuranceTaken = true;

            // Atskleidžiam dalintojo hole card
            Dealer.RevealHoleCard();

            if (Dealer.Hand.IsBlackjack())
            {
                // Insurance moka 2:1 (grąžinam 3x insurance)
                Player.Balance += insuranceCost * GameSettings.INSURANCE_PAYOUT;

                if (Player.Hand.IsBlackjack())
                {
                    // Abu turi blackjack - push pagrindiniame statyme, insurance laimi
                    Player.Balance += Player.CurrentBet;
                    EndRound("PUSH - DEALER BLACKJACK - INSURANCE PAYS 2:1");
                }
                else
                {
                    // Žaidėjas praranda pagrindinį statymą, bet insurance moka
                    EndRound("Dealer Blackjack! Insurance paid 2:1");
                }
            }
            else
            {
                // Dalintojas neturi blackjack - prarandame insurance, paslepiame kortą
                Dealer.Hand.Cards[1].IsFaceDown = true;

                if (Player.Hand.IsBlackjack())
                {
                    // Žaidėjo blackjack, dalintojas neturi - žaidėjas laimi!
                    Player.Balance += Player.CurrentBet * GameSettings.BLACKJACK_PAYOUT;
                    EndRound("Blackjack! You win! (Insurance lost)");
                }
                else
                {
                    // Tęsiame žaidimą
                    State = GameState.PlayerTurn;
                    Message = "Your turn";
                }
            }
        }

        /// <summary>
        /// Žaidėjas atsisako insurance.
        /// </summary>
        /// <remarks>
        /// Kai žaidėjas atsisako insurance, vis tiek tikriname ar
        /// dalintojas turi blackjack (nes dalintojas turi Ace upcard).
        /// </remarks>
        public void DeclineInsurance()
        {
            if (State != GameState.InsuranceOffered) return;

            // Tikrinam dealer blackjack (dealer turi ACE upcard)
            Dealer.RevealHoleCard();

            if (Dealer.Hand.IsBlackjack())
            {
                if (Player.Hand.IsBlackjack())
                {
                    // Abu turi blackjack - push
                    Player.Balance += Player.CurrentBet;
                    EndRound("PUSH - DEALER BLACKJACK");
                }
                else
                {
                    // Dalintojo blackjack, žaidėjas neturi - pralaimi
                    EndRound("Dealer Blackjack! You lose.");
                }
            }
            else
            {
                // Dalintojas neturi blackjack - paslepiame kortą ir tęsiame
                Dealer.Hand.Cards[1].IsFaceDown = true;

                if (Player.Hand.IsBlackjack())
                {
                    // Žaidėjo blackjack, dalintojas neturi - žaidėjas laimi!
                    Player.Balance += Player.CurrentBet * GameSettings.BLACKJACK_PAYOUT;
                    EndRound("Blackjack! You win!");
                }
                else
                {
                    // Normalus žaidimas
                    State = GameState.PlayerTurn;
                    Message = "Your turn";
                }
            }
        }

        // ═══════════════════════════════════════════════════════════════════════
        // METODAI: ŽAIDĖJO VEIKSMAI - HIT
        // ═══════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Žaidėjas pasiima dar vieną kortą.
        /// </summary>
        /// <remarks>
        /// PO HIT VEIKSMO:
        /// - Jei bust (>21): ranka pralaimėjo
        /// - Jei 21: automatinis stand
        /// - Kitu atveju: žaidėjas gali tęsti
        /// 
        /// CASH OUT LOGIKA:
        /// Cash out tampa galimas po pirmo hit split rankoje.
        /// </remarks>
        public void Hit()
        {
            if (State != GameState.PlayerTurn) return;

            var hand = Player.GetActiveHand();
            hand.AddCard(Shoe.DrawCard());

            // Atnaujinam CashOut galimybę pagal kortų skaičių
            if (Player.HasSplit && hand.CardCount == 2)
            {
                // Split scenarijus: pirmas hit duoda 2 kortas → cashout galimas
                CashOutAvailable = true;
            }
            else
            {
                // Arba ne split, arba daugiau nei 2 kortos → cashout išjungtas
                CashOutAvailable = false;
            }

            // Tikrinam rezultatą
            if (hand.IsBust())
            {
                HandleBust();
            }
            else if (hand.IsBlackjack())
            {
                // Blackjack - visada auto-stand
                HandleAutoStand("blackjack");
            }
            else if (hand.GetValue() == 21)
            {
                // 21 (ne blackjack) - visada auto-stand
                HandleAutoStand("21");
            }
        }

        /// <summary>
        /// Apdoroja bust situaciją.
        /// </summary>
        private void HandleBust()
        {
            if (Player.HasSplit && Player.ActiveHandIndex == 0)
            {
                // Pirma ranka bust - pereinam prie split rankos
                Player.ActiveHandIndex = 1;
                CashOutAvailable = false;
                Message = "First hand bust. Playing split hand...";
            }
            else if (Player.HasSplit && Player.ActiveHandIndex == 1)
            {
                // Split ranka bust - tikrinam ar ABUOS rankos bust
                if (Player.Hand.IsBust())
                {
                    // ABUOS rankos bust - baigiame iškart
                    Dealer.RevealHoleCard();
                    EndRound("Both hands bust! You lose.");
                }
                else
                {
                    // Pagrindinė ranka NE bust - dalintojas turi žaisti!
                    Stand();
                }
            }
            else
            {
                // Nesplit - viena ranka bust
                Dealer.RevealHoleCard();
                EndRound("Bust! You lose.");
            }
        }

        /// <summary>
        /// Apdoroja automatinį stand (21 arba blackjack).
        /// </summary>
        /// <param name="reason">Priežastis (21 arba blackjack)</param>
        private void HandleAutoStand(string reason)
        {
            if (Player.HasSplit && Player.ActiveHandIndex == 0)
            {
                // Pirma ranka 21/blackjack - pereinam prie split rankos
                Player.ActiveHandIndex = 1;
                CashOutAvailable = false;
                Message = $"First hand {reason}! Playing split hand...";
            }
            else
            {
                // Split ranka arba nesplit - auto-stand
                Stand();
            }
        }

        // ═══════════════════════════════════════════════════════════════════════
        // METODAI: ŽAIDĖJO VEIKSMAI - STAND
        // ═══════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Žaidėjas pasilieka su dabartine ranka.
        /// </summary>
        /// <remarks>
        /// Jei split: pereina prie kitos rankos.
        /// Jei ne split arba abi rankos baigtos: dalintojo ėjimas.
        /// </remarks>
        public void Stand()
        {
            if (State != GameState.PlayerTurn) return;

            CashOutAvailable = false;

            if (Player.HasSplit && Player.ActiveHandIndex == 0)
            {
                // Pereinam prie split rankos
                Player.ActiveHandIndex = 1;
                CashOutAvailable = false;
                Message = "Playing split hand...";
                return;
            }

            // Dalintojo ėjimas
            State = GameState.DealerTurn;
            Dealer.RevealHoleCard();
            Message = "Dealer's turn...";
        }

        // ═══════════════════════════════════════════════════════════════════════
        // METODAI: ŽAIDĖJO VEIKSMAI - DOUBLE
        // ═══════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Žaidėjas dvigubina statymą ir pasiima vieną kortą.
        /// </summary>
        /// <remarks>
        /// DOUBLE TAISYKLĖS:
        /// - Galimas tik su pradinėmis 2 kortomis
        /// - NEGALIMAS po split
        /// - Reikalauja pakankamo balanso
        /// - Po double automatiškai stand
        /// </remarks>
        public void Double()
        {
            if (State != GameState.PlayerTurn) return;
            if (Player.HasSplit) return;  // Negalima double po split!
            if (Player.GetActiveHand().CardCount != 2) return;
            if (Player.CurrentBet > Player.Balance) return;

            CashOutAvailable = false;
            Player.Balance -= Player.CurrentBet;
            Player.CurrentBet *= 2;

            var hand = Player.GetActiveHand();
            hand.AddCard(Shoe.DrawCard());

            if (hand.IsBust())
            {
                HandleDoubleBust();
            }
            else
            {
                // Po double automatiškai stand
                HandleDoubleStand();
            }
        }

        /// <summary>
        /// Apdoroja bust po double.
        /// </summary>
        private void HandleDoubleBust()
        {
            if (Player.HasSplit && Player.ActiveHandIndex == 0)
            {
                // Pirma ranka bust - pereinam prie split rankos
                Player.ActiveHandIndex = 1;
                Message = "First hand bust. Playing split hand...";
            }
            else if (Player.HasSplit && Player.ActiveHandIndex == 1)
            {
                // Split ranka bust po double - tikrinam ar ABUOS bust
                if (Player.Hand.IsBust())
                {
                    // ABUOS rankos bust - baigiame iškart
                    Dealer.RevealHoleCard();
                    EndRound("Both hands bust! You lose.");
                }
                else
                {
                    // Pagrindinė ranka NE bust - dalintojas turi žaisti!
                    Stand();
                }
            }
            else
            {
                // Nesplit - viena ranka bust po double
                Dealer.RevealHoleCard();
                EndRound("Bust! You lose.");
            }
        }

        /// <summary>
        /// Apdoroja stand po double.
        /// </summary>
        private void HandleDoubleStand()
        {
            if (Player.HasSplit && Player.ActiveHandIndex == 0)
            {
                // Pirma ranka baigta - pereinam prie split rankos
                Player.ActiveHandIndex = 1;
                Message = "Playing split hand...";
            }
            else
            {
                Stand();  // Auto-stand po double (dalintojo ėjimas)
            }
        }

        // ═══════════════════════════════════════════════════════════════════════
        // METODAI: ŽAIDĖJO VEIKSMAI - SPLIT
        // ═══════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Žaidėjas dalina ranką į dvi atskiras rankas.
        /// </summary>
        /// <remarks>
        /// SPLIT TAISYKLĖS:
        /// - Galimas tik su pora (dvi vienodos vertės kortos)
        /// - Reikalauja papildomo statymo (lygaus pradiniam)
        /// - Negalimas re-split (splitinti jau splitintą ranką)
        /// - Po split kiekviena ranka žaidžiama atskirai
        /// </remarks>
        public void Split()
        {
            if (State != GameState.PlayerTurn) return;
            if (!Player.Hand.CanSplit()) return;
            if (Player.CurrentBet > Player.Balance) return;

            CashOutAvailable = false;  // Reikia hit kad įgalinti cashout

            try
            {
                Player.Split();
                Message = "Playing first hand...";
            }
            catch
            {
                // Split nepavyko
            }
        }

        // ═══════════════════════════════════════════════════════════════════════
        // METODAI: ŽAIDĖJO VEIKSMAI - CASH OUT
        // ═══════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Žaidėjas pasiduoda ir atgauna 50% statymo.
        /// </summary>
        /// <remarks>
        /// CASH OUT TAISYKLĖS:
        /// - Grąžinama 50% dabartinio statymo
        /// - Galimas tik žaidėjo ėjimo metu
        /// - Jei split: tęsiama su kita ranka
        /// </remarks>
        public void CashOut()
        {
            if (State != GameState.PlayerTurn) return;
            if (!CashOutAvailable) return;

            // Grąžinam 50%
            decimal halfBet = Player.CurrentBet * GameSettings.CASHOUT_RETURN;
            Player.Balance += halfBet;

            if (Player.HasSplit && Player.ActiveHandIndex == 0)
            {
                // Pagrindinė ranka cashed out - pereinam prie split rankos
                Player.MainHandCashedOut = true;
                Player.ActiveHandIndex = 1;
                CashOutAvailable = false;
                Message = $"Main hand cashed out. ${halfBet} returned. Playing split hand...";
            }
            else if (Player.HasSplit && Player.ActiveHandIndex == 1)
            {
                // Split ranka cashed out - dalintojo ėjimas
                Player.SplitHandCashedOut = true;
                State = GameState.DealerTurn;
                Dealer.RevealHoleCard();
                Message = "Dealer's turn...";
                CashOutAvailable = false;
            }
            else
            {
                // Nesplit - raundas baigtas
                EndRound($"Cashed out. ${halfBet} returned.");
            }
        }

        // ═══════════════════════════════════════════════════════════════════════
        // METODAI: LAIMĖTOJO NUSTATYMAS
        // ═══════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Nustato laimėtoją ir apskaičiuoja išmokas.
        /// </summary>
        /// <remarks>
        /// IŠMOKŲ SKAIČIAVIMAS:
        /// - Blackjack: statymas × 2.5 (3:2)
        /// - Laimėjimas: statymas × 2 (1:1)
        /// - Push: statymas grąžinamas
        /// - Pralaimėjimas: statymas prarandamas
        /// - Bust: statymas prarandamas
        /// </remarks>
        public void DetermineWinner()
        {
            int dealerValue = Dealer.Hand.GetValue();
            bool dealerBust = Dealer.Hand.IsBust();

            decimal totalWin = 0;
            string hand1Result;
            string hand2Result = "";

            // Tikrinam pagrindinę ranką
            if (Player.MainHandCashedOut)
            {
                hand1Result = "CASH OUT";
            }
            else
            {
                hand1Result = EvaluateHand(Player.Hand, dealerValue, dealerBust, ref totalWin);
            }

            // Tikrinam split ranką
            if (Player.HasSplit && Player.SplitHand != null)
            {
                if (Player.SplitHandCashedOut)
                {
                    hand2Result = "CASH OUT";
                }
                else
                {
                    hand2Result = EvaluateHand(Player.SplitHand, dealerValue, dealerBust, ref totalWin);
                }
            }

            Player.Balance += totalWin;

            // Suformuojam pranešimą
            Message = FormatResultMessage(hand1Result, hand2Result, dealerValue, dealerBust);

            EndRound(Message);
        }

        /// <summary>
        /// Įvertina vienos rankos rezultatą.
        /// </summary>
        private string EvaluateHand(Hand hand, int dealerValue, bool dealerBust, ref decimal totalWin)
        {
            int playerValue = hand.GetValue();
            bool handBust = hand.IsBust();
            bool handBlackjack = hand.IsBlackjack();

            if (handBust)
            {
                return "BUST";
            }
            else if (handBlackjack)
            {
                // Blackjack moka 2.5x (statymas + 1.5x laimėjimas)
                totalWin += Player.CurrentBet * GameSettings.BLACKJACK_PAYOUT;
                return "BLACKJACK";
            }
            else if (dealerBust || playerValue > dealerValue)
            {
                totalWin += Player.CurrentBet * 2;
                return "WIN";
            }
            else if (playerValue == dealerValue)
            {
                totalWin += Player.CurrentBet;
                return "PUSH";
            }
            else
            {
                return "LOSE";
            }
        }

        /// <summary>
        /// Suformuoja rezultato pranešimą.
        /// </summary>
        private string FormatResultMessage(string hand1Result, string hand2Result, int dealerValue, bool dealerBust)
        {
            if (Player.HasSplit)
            {
                // Split rankos - visada rodome detalius rezultatus
                if (dealerBust)
                {
                    return $"HAND 1: {hand1Result} | HAND 2: {hand2Result} | DEALER BUST";
                }
                else
                {
                    return $"HAND 1: {hand1Result} | HAND 2: {hand2Result} | DEALER: {dealerValue}";
                }
            }
            else
            {
                if (dealerBust)
                {
                    return "DEALER BUST! YOU WIN!";
                }
                else if (hand1Result == "BLACKJACK")
                {
                    return "Blackjack! You win!";
                }
                else if (hand1Result == "WIN")
                {
                    return "You win!";
                }
                else if (hand1Result == "PUSH")
                {
                    return "Push!";
                }
                else
                {
                    return "Dealer wins!";
                }
            }
        }

        // ═══════════════════════════════════════════════════════════════════════
        // METODAI: RAUNDO VALDYMAS
        // ═══════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Užbaigia raundą.
        /// </summary>
        /// <param name="message">Rezultato pranešimas</param>
        private void EndRound(string message)
        {
            // VISADA atskleidžiam dalintojo hole card raundo pabaigoje
            Dealer.RevealHoleCard();

            State = GameState.RoundEnd;
            Message = message;
            Player.CurrentBet = 0;
            CashOutAvailable = false;
        }

        /// <summary>
        /// Pradeda naują raundą.
        /// </summary>
        /// <remarks>
        /// VEIKSMAI:
        /// 1. Tikrina ar pakanka balanso minimaliam statymui
        /// 2. Jei reikia - maišo batą
        /// 3. Išvalo rankas
        /// 4. Atstato būseną į Betting
        /// </remarks>
        public void NewRound()
        {
            // Game Over jei mažiau nei minimalus statymas
            if (Player.Balance < GameSettings.MINIMUM_BET)
            {
                Message = "Game Over! Insufficient funds for minimum bet.";
                return;
            }

            // Tikrinam ar reikia maišyti batą (cutting card buvo pasiekta)
            if (NeedsShuffle)
            {
                Shoe.ResetShoe();
                NeedsShuffle = false;
                CuttingCardJustReached = false;
            }

            // Išvalome kortas iš ankstesnio raundo
            Player.ClearHands();
            Dealer.ClearHand();

            State = GameState.Betting;
            Message = "Place your bet";
            InsuranceTaken = false;
            CashOutAvailable = false;
        }
    }
}
