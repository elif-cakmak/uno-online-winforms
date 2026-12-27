using UNO.Client.Forms;
using UNO.Client.Network;

namespace UNO.Client
{
    public class GameForm : Form
    {
        public bool ReturnToLobbyRequested { get; private set; } = false;
        public bool RepeatToRoomRequested { get; private set; } = false;
        public event Action? RepeatRequested;
        private readonly ClientManager clientManager;
        private readonly MessageReceiver messageReceiver;

        private Panel pnlTopBar = new Panel();
        private Panel pnlTable = new Panel();
        private Panel pnlCenter = new Panel();
        private Panel pnlRight = new Panel();
        private Panel pnlPlayers = new Panel();
        private Panel pnlMessages = new Panel();
        private Panel pnlAction = new Panel();
        private Panel pnlUnoAlert = new Panel();
        private Label lblUnoAlert = new Label();
        private System.Windows.Forms.Timer unoAlertTimer = new System.Windows.Forms.Timer();

        private FlowLayoutPanel pnlHand = new FlowLayoutPanel();

        private Label lblStatus = new Label();
        private Label lblTurn = new Label();
        private Label lblTimer = new Label();
        private Label lblColor = new Label();
        private Label lblCardCount = new Label();
        private Label lblPlayersTitle = new Label();
        private Label lblMessagesTitle = new Label();
        private Label lblUnoEffect = new Label();
        private System.Windows.Forms.Timer unoEffectTimer = new System.Windows.Forms.Timer();

        private ListBox lstPlayers = new ListBox();
        private ListBox lstMessages = new ListBox();

        private TextBox txtChat = new TextBox();

        private Button btnConnect = new Button();
        private Button btnReady = new Button();
        private Button btnUno = new Button();
        private Button btnDraw = new Button();
        private Button btnRestart = new Button();
        
        private Button btnSend = new Button();

        private UnoCardButton topCardView = new UnoCardButton("Red-One");

        private string myPlayerName = "";
        private string currentTurnPlayer = "";

        private int remainingSeconds = 30;
        private int realPlayerCount = 2;

        private List<string> gameResults = new List<string>();
        private string winnerPlayer = "";

        private System.Windows.Forms.Timer uiTimer = new System.Windows.Forms.Timer();

        public GameForm()
        {
            clientManager = new ClientManager();
            messageReceiver = new MessageReceiver();

            InitializeGameForm();
        }

        public GameForm(string playerName, ClientManager clientManager, MessageReceiver messageReceiver)
        {
            myPlayerName = playerName;
            ProfileStore.CurrentProfile.PlayerName = playerName;

            this.clientManager = clientManager;
            this.messageReceiver = messageReceiver;

            InitializeGameForm();

            btnConnect.Enabled = false;
            lblStatus.Text = "Bağlandı";
        }

        private void InitializeGameForm()
        {
            Text = "UNO Online - Oyun";
            Width = 1380;
            Height = 820;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(14, 18, 38);

            CreateUI();

            uiTimer.Interval = 1000;
            uiTimer.Tick += UiTimer_Tick;
            unoAlertTimer.Interval = 2000;
            unoAlertTimer.Tick += (s, e) =>
            {
                pnlUnoAlert.Visible = false;
                unoAlertTimer.Stop();
            };
            unoEffectTimer.Interval = 1800;
            unoEffectTimer.Tick += (s, e) =>
            {
                lblUnoEffect.Visible = false;
                unoEffectTimer.Stop();
            };
        }

        private void CreateUI()
        {
            pnlTopBar.Location = new Point(20, 15);
            pnlTopBar.Size = new Size(1320, 70);
            pnlTopBar.BackColor = Color.FromArgb(22, 27, 55);
            pnlTopBar.BorderStyle = BorderStyle.FixedSingle;

            btnConnect.Text = "Bağlan";
            btnConnect.Location = new Point(15, 16);
            btnConnect.Size = new Size(90, 38);
            btnConnect.BackColor = Color.FromArgb(190, 30, 30);
            btnConnect.ForeColor = Color.White;
            btnConnect.FlatStyle = FlatStyle.Flat;
            btnConnect.Click += btnConnect_Click;

            btnReady.Text = "Hazır";
            btnReady.Location = new Point(115, 16);
            btnReady.Size = new Size(90, 38);
            btnReady.BackColor = Color.ForestGreen;
            btnReady.ForeColor = Color.White;
            btnReady.FlatStyle = FlatStyle.Flat;
            btnReady.Visible = false;

            btnReady.Click += btnReady_Click;

            btnRestart.Text = "Yeniden";
            btnRestart.Location = new Point(215, 16);
            btnRestart.Size = new Size(100, 38);
            btnRestart.BackColor = Color.DimGray;
            btnRestart.ForeColor = Color.White;
            btnRestart.FlatStyle = FlatStyle.Flat;
            btnRestart.Visible = false;
            btnRestart.Click += btnRestart_Click;

           

            lblStatus.Text = "Bağlantı yok";
            lblStatus.Location = new Point(455, 24);
            lblStatus.Size = new Size(160, 25);
            lblStatus.ForeColor = Color.White;

            lblTurn.Text = "Sıra: -";
            lblTurn.Font = new Font("Arial", 12, FontStyle.Bold);
            lblTurn.Location = new Point(720, 20);
            lblTurn.Size = new Size(250, 30);
            lblTurn.ForeColor = Color.White;
            lblTurn.TextAlign = ContentAlignment.MiddleCenter;

            lblTimer.Text = "Süre: -";
            lblTimer.Font = new Font("Arial", 14, FontStyle.Bold);
            lblTimer.Location = new Point(1080, 18);
            lblTimer.Size = new Size(160, 35);
            lblTimer.ForeColor = Color.Gold;
            lblTimer.TextAlign = ContentAlignment.MiddleCenter;

            pnlTopBar.Controls.Add(btnConnect);
            pnlTopBar.Controls.Add(btnReady);
            pnlTopBar.Controls.Add(btnRestart);
            
            pnlTopBar.Controls.Add(lblStatus);
            pnlTopBar.Controls.Add(lblTurn);
            pnlTopBar.Controls.Add(lblTimer);

            pnlTable.Location = new Point(20, 100);
            pnlTable.Size = new Size(960, 500);
            pnlTable.BackColor = Color.FromArgb(80, 15, 25);
            pnlTable.BorderStyle = BorderStyle.FixedSingle;

            pnlCenter.Location = new Point(360, 130);
            pnlCenter.Size = new Size(270, 240);
            pnlCenter.BackColor = Color.FromArgb(120, 20, 35);
            pnlCenter.BorderStyle = BorderStyle.FixedSingle;

            Label lblDeck = new Label();
            lblDeck.Text = "UNO";
            lblDeck.Font = new Font("Arial", 18, FontStyle.Bold | FontStyle.Italic);
            lblDeck.ForeColor = Color.Gold;
            lblDeck.TextAlign = ContentAlignment.MiddleCenter;
            lblDeck.BackColor = Color.Black;
            lblDeck.Location = new Point(15, 35);
            lblDeck.Size = new Size(100, 125);
            lblDeck.BorderStyle = BorderStyle.FixedSingle;

            topCardView.Location = new Point(135, 25);
            topCardView.Size = new Size(85, 125);
            topCardView.Enabled = false;

            lblColor.Text = "Renk: -";
            lblColor.Font = new Font("Arial", 11, FontStyle.Bold);
            lblColor.ForeColor = Color.White;
            lblColor.TextAlign = ContentAlignment.MiddleCenter;
            lblColor.Location = new Point(25, 175);
            lblColor.Size = new Size(200, 30);

            pnlCenter.Controls.Add(lblDeck);
            pnlCenter.Controls.Add(topCardView);
            pnlCenter.Controls.Add(lblColor);

            btnUno.Text = "UNO!";
            btnUno.Font = new Font("Arial", 26, FontStyle.Bold);
            btnUno.Location = new Point(35, 380);
            btnUno.Size = new Size(150, 80);
            btnUno.BackColor = Color.FromArgb(220, 30, 30);
            btnUno.ForeColor = Color.White;
            btnUno.FlatStyle = FlatStyle.Flat;
            btnUno.Click += btnUno_Click;

            btnDraw.Text = "🂠\nKART ÇEK";
            btnDraw.Font = new Font("Arial", 13, FontStyle.Bold);
            btnDraw.Location = new Point(770, 380);
            btnDraw.Size = new Size(150, 80);
            btnDraw.BackColor = Color.FromArgb(30, 35, 55);
            btnDraw.ForeColor = Color.White;
            btnDraw.FlatStyle = FlatStyle.Flat;
            btnDraw.Click += btnDraw_Click;

            pnlTable.Controls.Add(pnlCenter);
            pnlTable.Controls.Add(btnUno);
            pnlTable.Controls.Add(btnDraw);

            pnlRight.Location = new Point(1010, 100);
            pnlRight.Size = new Size(330, 650);
            pnlRight.BackColor = Color.FromArgb(14, 18, 38);

            pnlPlayers.Location = new Point(0, 0);
            pnlPlayers.Size = new Size(330, 190);
            pnlPlayers.BackColor = Color.FromArgb(22, 27, 55);
            pnlPlayers.BorderStyle = BorderStyle.FixedSingle;

            lblPlayersTitle.Text = "Oyuncular";
            lblPlayersTitle.Font = new Font("Arial", 15, FontStyle.Bold);
            lblPlayersTitle.ForeColor = Color.White;
            lblPlayersTitle.Location = new Point(15, 12);
            lblPlayersTitle.Size = new Size(250, 30);

            lstPlayers.Location = new Point(15, 50);
            lstPlayers.Size = new Size(300, 125);
            lstPlayers.BackColor = Color.FromArgb(22, 27, 55);
            lstPlayers.ForeColor = Color.White;
            lstPlayers.Font = new Font("Arial", 11, FontStyle.Bold);
            lstPlayers.BorderStyle = BorderStyle.None;

            pnlPlayers.Controls.Add(lblPlayersTitle);
            pnlPlayers.Controls.Add(lstPlayers);

            pnlMessages.Location = new Point(0, 215);
            pnlMessages.Size = new Size(330, 335);
            pnlMessages.BackColor = Color.FromArgb(22, 27, 55);
            pnlMessages.BorderStyle = BorderStyle.FixedSingle;

            lblMessagesTitle.Text = "Oyun Akışı";
            lblMessagesTitle.Font = new Font("Arial", 15, FontStyle.Bold);
            lblMessagesTitle.ForeColor = Color.White;
            lblMessagesTitle.Location = new Point(15, 12);
            lblMessagesTitle.Size = new Size(250, 30);

            lstMessages.Location = new Point(15, 50);
            lstMessages.Size = new Size(300, 260);
            lstMessages.BackColor = Color.FromArgb(22, 27, 55);
            lstMessages.ForeColor = Color.White;
            lstMessages.Font = new Font("Arial", 9, FontStyle.Bold);
            lstMessages.BorderStyle = BorderStyle.None;

            pnlMessages.Controls.Add(lblMessagesTitle);
            pnlMessages.Controls.Add(lstMessages);

            pnlAction.Location = new Point(0, 570);
            pnlAction.Size = new Size(330, 80);
            pnlAction.BackColor = Color.FromArgb(22, 27, 55);
            pnlAction.BorderStyle = BorderStyle.FixedSingle;

            txtChat.PlaceholderText = "Kısa mesaj yaz...";
            txtChat.Location = new Point(15, 25);
            txtChat.Size = new Size(210, 28);

            btnSend.Text = "Gönder";
            btnSend.Location = new Point(235, 23);
            btnSend.Size = new Size(80, 32);
            btnSend.BackColor = Color.MediumPurple;
            btnSend.ForeColor = Color.White;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Click += btnSend_Click;

            pnlAction.Controls.Add(txtChat);
            pnlAction.Controls.Add(btnSend);

            pnlRight.Controls.Add(pnlPlayers);
            pnlRight.Controls.Add(pnlMessages);
            pnlRight.Controls.Add(pnlAction);

            lblCardCount.Text = "Kart Sayısı: 0";
            lblCardCount.Font = new Font("Arial", 11, FontStyle.Bold);
            lblCardCount.ForeColor = Color.White;
            lblCardCount.Location = new Point(25, 615);
            lblCardCount.Size = new Size(200, 25);

            pnlHand.Location = new Point(20, 630);
            pnlHand.Size = new Size(960, 135);
            pnlHand.Padding = new Padding(8, 6, 8, 6);
            pnlHand.BackColor = Color.FromArgb(12, 45, 35);
            pnlHand.BorderStyle = BorderStyle.FixedSingle;
            pnlHand.AutoScroll = true;
            pnlHand.WrapContents = false;

            Controls.Add(pnlTopBar);
            Controls.Add(pnlTable);
            Controls.Add(pnlRight);
            Controls.Add(lblCardCount);
            Controls.Add(pnlHand);
            pnlUnoAlert.Location = new Point(390, 260);
            pnlUnoAlert.Size = new Size(560, 120);
            pnlUnoAlert.BackColor = Color.FromArgb(210, 20, 20, 20);
            pnlUnoAlert.BorderStyle = BorderStyle.FixedSingle;
            pnlUnoAlert.Visible = false;

            lblUnoAlert.Text = "";
            lblUnoAlert.Font = new Font("Arial", 28, FontStyle.Bold);
            lblUnoAlert.ForeColor = Color.Gold;
            lblUnoAlert.TextAlign = ContentAlignment.MiddleCenter;
            lblUnoAlert.Dock = DockStyle.Fill;

            pnlUnoAlert.Controls.Add(lblUnoAlert);

            Controls.Add(pnlUnoAlert);
            pnlUnoAlert.BringToFront();
            lblUnoEffect.Text = "";
            lblUnoEffect.Font = new Font("Arial", 34, FontStyle.Bold);
            lblUnoEffect.ForeColor = Color.Gold;
            lblUnoEffect.BackColor = Color.FromArgb(180, 0, 0, 0);
            lblUnoEffect.TextAlign = ContentAlignment.MiddleCenter;
            lblUnoEffect.Location = new Point(360, 260);
            lblUnoEffect.Size = new Size(600, 120);
            lblUnoEffect.Visible = false;

            Controls.Add(lblUnoEffect);
            lblUnoEffect.BringToFront();

            btnDraw.Enabled = false;
        }

        public void HandleGameMessage(string message)
        {
            HandleServerMessage(message);
        }

        private async void btnConnect_Click(object? sender, EventArgs e)
        {
            bool connected = await clientManager.Connect();

            if (!connected)
            {
                lblStatus.Text = "Bağlantı başarısız";
                return;
            }

            lblStatus.Text = "Bağlandı";

            if (string.IsNullOrWhiteSpace(myPlayerName))
                myPlayerName = "AUTO";

            await clientManager.Send("JOIN|" + myPlayerName);

            ProfileStore.CurrentProfile.PlayerName = myPlayerName;
            btnConnect.Enabled = false;

            var stream = clientManager.GetStream();

            if (stream != null)
            {
                _ = Task.Run(() =>
                    messageReceiver.Receive(stream, HandleServerMessage)
                );
            }
        }

        private async void btnReady_Click(object? sender, EventArgs e)
        {
            await clientManager.Send("ROOM_READY");

            btnReady.Text = "Hazırsın";
            btnReady.BackColor = Color.DarkGreen;
            btnReady.Enabled = false;
        }

        private async void btnDraw_Click(object? sender, EventArgs e)
        {
            await clientManager.Send("DRAW");
        }

        private async void btnUno_Click(object? sender, EventArgs e)
        {
            await clientManager.Send("UNO");
        }

        private async void btnRestart_Click(object? sender, EventArgs e)
        {
            await clientManager.Send("RESTART");
        }

        private async void btnSend_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtChat.Text))
                return;

            await clientManager.Send("CHAT|" + txtChat.Text);
            txtChat.Clear();
        }

        private void HandleServerMessage(string message)
        {
            if (InvokeRequired)
            {
                Invoke(() => HandleServerMessage(message));
                return;
            }

            if (message.StartsWith("ROOM_LIST|"))
                return;

            if (message.StartsWith("HAND|"))
            {
                ShowHand(message.Substring(5));
            }
            else if (message.StartsWith("TOPCARD|"))
            {
                string cardText = message.Substring(8);
                topCardView.CardText = cardText == "-" ? "Red-One" : cardText;
                topCardView.Invalidate();
            }
            else if (message.StartsWith("CURRENTCOLOR|"))
            {
                lblColor.Text = "Renk: " + message.Substring(13);
            }
            else if (message.StartsWith("TURN|"))
            {
                currentTurnPlayer = message.Substring(5);

                lblTurn.Text = "Sıra: " + currentTurnPlayer;
                lblTurn.ForeColor =
                    currentTurnPlayer == myPlayerName ? Color.LightGreen : Color.White;

                remainingSeconds = 30;
                lblTimer.Text = "Süre: 30";
                lblTimer.ForeColor = Color.Gold;
                uiTimer.Start();

                AddMessage("Sıra: " + currentTurnPlayer);
                UpdateCardButtonsEnabled();
            }
            else if (message.StartsWith("ROOM_PLAYERS|"))
            {
                ShowPlayers(message.Substring(13));
            }
            else if (message.StartsWith("SERVER|"))
            {
                string text = message.Substring(7);
                AddMessage(text);

                if (text.StartsWith("Hoş geldin "))
                {
                    myPlayerName = text.Replace("Hoş geldin ", "");
                    ProfileStore.CurrentProfile.PlayerName = myPlayerName;
                }
            }
            else if (message.StartsWith("GAME|"))
            {
                gameResults.Clear();
                winnerPlayer = "";
                AddMessage(message.Substring(5));
            }
            else if (message.StartsWith("PLAYED|"))
            {
                string[] parts = message.Split('|');

                if (parts.Length >= 3)
                    AddMessage(parts[1] + " oynadı: " + parts[2]);
            }
            else if (message.StartsWith("DRAW|"))
            {
                AddMessage(message.Substring(5));
            }
            else if (message.StartsWith("EFFECT|"))
            {
                AddMessage(message.Substring(7));
            }
            else if (message.StartsWith("TIMEOUT|"))
            {
                AddMessage(message.Substring(8));
            }
            else if (message.StartsWith("UNO|"))
            {
                string text = message.Substring(4);
                AddMessage(text);

                ShowUnoAlert("UNO!", Color.Gold);
            }
            else if (message.StartsWith("UNO_WARNING|"))
            {
                string text = message.Substring(12);
                AddMessage(text);

                ShowUnoAlert("UNO DEMEYİ UNUTMA!", Color.Orange);
            }
            else if (message.StartsWith("UNO_PENALTY|"))
            {
                string text = message.Substring(12);
                AddMessage(text);

                ShowUnoAlert("+2 CEZA!", Color.Red);
            }
            else if (message.StartsWith("UNO_INFO|"))
            {
                string text = message.Substring(9);

                AddMessage(text);
            }
            else if (message.StartsWith("GAMEOVER|"))
            {
                winnerPlayer = message.Substring(9).Replace("Kazanan:", "").Trim();

                AddMessage("Kazanan: " + winnerPlayer);

                ProfileStore.CurrentProfile.PlayedGames++;

                uiTimer.Stop();
                remainingSeconds = 30;
                lblTimer.Text = "Süre: -";

                lblTurn.Text = "Oyun bitti";
                lblTurn.ForeColor = Color.White;

                btnReady.Enabled = false;
                btnRestart.Enabled = false;

                btnDraw.Enabled = false;
                btnUno.Enabled = false;

                foreach (Control control in pnlHand.Controls)
                    control.Enabled = false;
            }
            else if (message.StartsWith("RANK|"))
            {
                string[] parts = message.Split('|');

                if (parts.Length >= 4)
                {
                    string rankLine =
                        parts[1] + ". " +
                        parts[2] +
                        "  |  Kalan Puan: " +
                        parts[3];

                    AddMessage(rankLine);
                    gameResults.Add(rankLine);

                    if (parts[2] == myPlayerName)
                    {
                        int score = 0;
                        int.TryParse(parts[3], out score);

                        ProfileStore.CurrentProfile.LastGameScore = score;
                        ProfileStore.CurrentProfile.TotalScore += score;

                        if (parts[1] == "1")
                            ProfileStore.CurrentProfile.WonGames++;
                    }

                    if (gameResults.Count >= realPlayerCount)
                    {
                        UNO.Client.Forms.ResultForm resultForm =
                            new UNO.Client.Forms.ResultForm(winnerPlayer, gameResults);

                        resultForm.ShowDialog();

                        if (resultForm.GoLobby)
                        {
                            ReturnToLobbyRequested = true;
                            RepeatToRoomRequested = false;

                            _ = clientManager.Send("LEAVE_ROOM");
                            Close();
                        }
                        else
                        {
                            ReturnToLobbyRequested = false;
                            RepeatToRoomRequested = true;

                            Close();
                        }

                        gameResults.Clear();
                    }
                }
            }
            else if (message.StartsWith("ERROR|"))
            {
                AddMessage("Hata: " + message.Substring(6));
            }
            else if (message.StartsWith("DECKCOUNT|"))
            {
                AddMessage("Kalan deste: " + message.Substring(10));
            }
            else if (message.StartsWith("RESET|"))
            {
                ResetScreen();
                AddMessage(message.Substring(6));
            }
            else
            {
                AddMessage(message);
            }

            ScrollMessagesToBottom();
        }

        private void ShowHand(string handText)
        {
            pnlHand.Controls.Clear();

            string[] cards =
                handText.Split(',', StringSplitOptions.RemoveEmptyEntries);

            lblCardCount.Text = "Kart Sayısı: " + cards.Length;

            foreach (string card in cards)
            {
                UnoCardButton cardButton = new UnoCardButton(card);

                cardButton.Tag = card;
                cardButton.Size = new Size(82, 115);
                cardButton.Margin = new Padding(6, 4, 6, 4);

                cardButton.Click += async (s, e) =>
                {
                    string selectedCard = cardButton.Tag.ToString()!;

                    if (selectedCard.StartsWith("Wild"))
                    {
                        string color = AskColor();
                        await clientManager.Send("PLAY|" + selectedCard + "|" + color);
                    }
                    else
                    {
                        await clientManager.Send("PLAY|" + selectedCard);
                    }
                };

                pnlHand.Controls.Add(cardButton);
            }

            UpdateCardButtonsEnabled();
        }

        private void ShowPlayers(string playerText)
        {
            lstPlayers.Items.Clear();

            string[] players =
                playerText.Split(',', StringSplitOptions.RemoveEmptyEntries);

            realPlayerCount = 0;

            foreach (string player in players)
            {
                if (player == "Boş Slot")
                    continue;

                realPlayerCount++;

                string cleanName = player
                    .Replace("(Hazır)", "")
                    .Replace("(Bekliyor)", "")
                    .Trim();

                if (player.Contains("(Hazır)"))
                    lstPlayers.Items.Add("● " + cleanName + "   ✓ Hazır");
                else
                    lstPlayers.Items.Add("● " + cleanName + "   Bekliyor");
            }
        }

        private void UpdateCardButtonsEnabled()
        {
            bool isMyTurn = myPlayerName == currentTurnPlayer;

            foreach (Control control in pnlHand.Controls)
                control.Enabled = isMyTurn;

            btnDraw.Enabled = isMyTurn;
        }

        private void DisableGameButtons()
        {
            foreach (Control control in pnlHand.Controls)
                control.Enabled = false;

            btnDraw.Enabled = false;
            btnUno.Enabled = false;
            btnReady.Enabled = false;
        }

        private void ResetScreen()
        {
            uiTimer.Stop();
            remainingSeconds = 30;
            lblTimer.Text = "Süre: -";
            lblTimer.ForeColor = Color.Gold;

            gameResults.Clear();
            winnerPlayer = "";

            pnlHand.Controls.Clear();
            lblCardCount.Text = "Kart Sayısı: 0";

            topCardView.CardText = "Red-One";
            topCardView.Invalidate();

            lblColor.Text = "Renk: -";
            lblTurn.Text = "Sıra: -";
            lblTurn.ForeColor = Color.White;

            btnReady.Enabled = false;
            btnRestart.Enabled = false;
            btnDraw.Enabled = false;
            btnUno.Enabled = false;
            btnReady.BackColor = Color.ForestGreen;

            btnUno.Enabled = true;
            btnDraw.Enabled = false;
        }

        private void AddMessage(string text)
        {
            string time = DateTime.Now.ToString("HH:mm:ss");
            lstMessages.Items.Add("[" + time + "] " + text);
        }

        private void ScrollMessagesToBottom()
        {
            if (lstMessages.Items.Count > 0)
                lstMessages.TopIndex = lstMessages.Items.Count - 1;
        }

        private void UiTimer_Tick(object? sender, EventArgs e)
        {
            if (remainingSeconds > 0)
            {
                remainingSeconds--;

                lblTimer.Text = "Süre: " + remainingSeconds;

                lblTimer.ForeColor =
                    remainingSeconds <= 5 ? Color.Red : Color.Gold;
            }
        }

        private string AskColor()
        {
            Form colorForm = new Form();

            colorForm.Text = "Renk Seç";
            colorForm.Size = new Size(320, 160);
            colorForm.StartPosition = FormStartPosition.CenterParent;

            string selectedColor = "Red";

            string[] colors =
            {
                "Red",
                "Blue",
                "Green",
                "Yellow"
            };

            int left = 20;

            foreach (string color in colors)
            {
                Button button = new Button();

                button.Text = color;
                button.Location = new Point(left, 40);
                button.Size = new Size(65, 35);
                button.FlatStyle = FlatStyle.Flat;

                if (color == "Red")
                {
                    button.BackColor = Color.Red;
                    button.ForeColor = Color.White;
                }
                else if (color == "Blue")
                {
                    button.BackColor = Color.Blue;
                    button.ForeColor = Color.White;
                }
                else if (color == "Green")
                {
                    button.BackColor = Color.Green;
                    button.ForeColor = Color.White;
                }
                else if (color == "Yellow")
                {
                    button.BackColor = Color.Gold;
                    button.ForeColor = Color.Black;
                }

                button.Click += (s, e) =>
                {
                    selectedColor = color;
                    colorForm.Close();
                };

                colorForm.Controls.Add(button);
                left += 70;
            }

            colorForm.ShowDialog();

            return selectedColor;
        }

        

        private void ShowUnoEffect(string text, Color color)
        {
            lblUnoEffect.Text = text;
            lblUnoEffect.ForeColor = color;
            lblUnoEffect.Visible = true;
            lblUnoEffect.BringToFront();

            unoEffectTimer.Stop();
            unoEffectTimer.Start();
        }

        private void ShowUnoAlert(string text, Color color)
        {
            lblUnoAlert.Text = text;
            lblUnoAlert.ForeColor = color;

            pnlUnoAlert.Visible = true;
            pnlUnoAlert.BringToFront();

            unoAlertTimer.Stop();
            unoAlertTimer.Start();
        }
    }
}