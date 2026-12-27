using UNO.Client.Network;

namespace UNO.Client.Forms
{
    public class RoomForm : Form
    {
        private string playerName;
        private int roomId;
        private string roomName;
        private int maxPlayers;

        private ClientManager clientManager;
        private MessageReceiver messageReceiver;
        private LobbyForm lobbyForm;

        private GameForm? activeGameForm = null;

        private Button btnBack = new Button();
        private Label lblTitle = new Label();
        private Label lblRoomInfo = new Label();
        private Label lblPlayerCount = new Label();

        private Panel pnlPlayers = new Panel();
        private Panel pnlChat = new Panel();

        private Label lblPlayersTitle = new Label();
        private Label lblChatTitle = new Label();

        private ListBox lstPlayers = new ListBox();
        private ListBox lstChat = new ListBox();

        private TextBox txtMessage = new TextBox();
        private Button btnSend = new Button();
        private Button btnReady = new Button();
        private Button btnStart = new Button();
        private bool isRoomOwner;
        private bool waitingAfterRepeat = false;

        public RoomForm(
    string playerName,
    ClientManager clientManager,
    MessageReceiver messageReceiver,
    int roomId,
    string roomName,
    int maxPlayers,
    LobbyForm lobbyForm,
    bool isRoomOwner

            )
        {
            this.playerName = playerName;
            this.clientManager = clientManager;
            this.messageReceiver = messageReceiver;
            this.roomId = roomId;
            this.roomName = roomName;
            this.maxPlayers = maxPlayers;
            this.lobbyForm = lobbyForm;
            this.isRoomOwner = isRoomOwner;

            Text = "UNO Online - Bekleme Odası";
            Width = 1000;
            Height = 620;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UITheme.Background;

            CreateUI();
        }

        private void CreateUI()
        {
            
            btnBack.Text = "‹  LOBİYE DÖN";
            btnBack.Location = new Point(25, 25);
            btnBack.Size = new Size(155, 38);
            btnBack.BackColor = Color.FromArgb(35, 35, 60);
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Arial", 9, FontStyle.Bold);
            btnBack.Click += btnBack_Click;

            lblTitle.Text = roomName;
            lblTitle.Font = new Font("Arial", 26, FontStyle.Bold);
            lblTitle.ForeColor = UITheme.Gold;
            lblTitle.ForeColor = Color.White;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(250, 22);
            lblTitle.Size = new Size(500, 45);
            lblTitle.AutoEllipsis = true;


            lblRoomInfo.Text = "Bekleme Odası";
            lblRoomInfo.Font = new Font("Arial", 11, FontStyle.Regular);
            lblRoomInfo.ForeColor = Color.LightGray;
            lblRoomInfo.TextAlign = ContentAlignment.MiddleCenter;
            lblRoomInfo.Location = new Point(390, 70);
            lblRoomInfo.Size = new Size(220, 25);

            lblPlayerCount.Text = "0 / " + maxPlayers + "\nOyuncu";
            lblPlayerCount.Font = new Font("Arial", 10, FontStyle.Bold);
            lblPlayerCount.ForeColor = Color.White;
            lblPlayerCount.TextAlign = ContentAlignment.MiddleCenter;
            lblPlayerCount.BackColor = Color.FromArgb(26, 24, 50);
            lblPlayerCount.Location = new Point(840, 25);
            lblPlayerCount.Size = new Size(110, 58);
            lblPlayerCount.BorderStyle = BorderStyle.FixedSingle;

            pnlPlayers.Location = new Point(55, 115);
            pnlPlayers.Size = new Size(330, 380);
            pnlPlayers.BackColor = UITheme.Panel;
            pnlPlayers.BorderStyle = BorderStyle.FixedSingle;

            lblPlayersTitle.Text = "OYUNCULAR";
            lblPlayersTitle.Font = new Font("Arial", 12, FontStyle.Bold);
            lblPlayersTitle.ForeColor = UITheme.Gold;
            lblPlayersTitle.Location = new Point(20, 15);
            lblPlayersTitle.Size = new Size(200, 25);

            lstPlayers.Location = new Point(20, 50);
            lstPlayers.Size = new Size(285, 210);
            lstPlayers.BackColor = Color.FromArgb(25, 18, 48);
            lstPlayers.ForeColor = Color.White;
            lstPlayers.Font = new Font("Arial", 11, FontStyle.Bold);
            lstPlayers.BorderStyle = BorderStyle.None;

            btnReady.Text = "HAZIRIM ✓";

            btnReady.Location = new Point(40, 300);

            btnReady.Size = new Size(245, 52);

            UITheme.StyleButton(
    btnReady,
    UITheme.Green,
    UITheme.GreenHover
);

            btnReady.Font = new Font("Arial", 16, FontStyle.Bold);

            btnReady.FlatAppearance.BorderSize = 0;

            btnReady.TextAlign = ContentAlignment.MiddleCenter;
            btnReady.Click += btnReady_Click;

            pnlPlayers.Controls.Add(lblPlayersTitle);
            pnlPlayers.Controls.Add(lstPlayers);
            pnlPlayers.Controls.Add(btnReady);

            pnlChat.Location = new Point(430, 115);
            pnlChat.Size = new Size(500, 330);
            pnlChat.BackColor = UITheme.Panel;
            pnlChat.BorderStyle = BorderStyle.FixedSingle;

            lblChatTitle.Text = "SOHBET";
            lblChatTitle.Font = new Font("Arial", 12, FontStyle.Bold);
            lblChatTitle.ForeColor = UITheme.Gold;
            lblChatTitle.Location = new Point(20, 15);
            lblChatTitle.Size = new Size(200, 25);

            lstChat.Location = new Point(20, 50);
            lstChat.Size = new Size(455, 210);
            lstChat.BackColor = Color.FromArgb(25, 18, 48);
            lstChat.ForeColor = Color.White;
            lstChat.Font = new Font("Arial", 10, FontStyle.Bold);
            lstChat.BorderStyle = BorderStyle.None;

            txtMessage.PlaceholderText = "Mesajınızı yazın...";
            txtMessage.Location = new Point(20, 275);
            txtMessage.Size = new Size(330, 32);

            btnSend.Text = "GÖNDER";
            btnSend.Location = new Point(365, 273);
            btnSend.Size = new Size(110, 32);
            UITheme.StyleButton(
    btnSend,
    UITheme.Blue,
    UITheme.BlueHover
);
            btnSend.Font = new Font("Arial", 9, FontStyle.Bold);
            btnSend.Click += btnSend_Click;

            pnlChat.Controls.Add(lblChatTitle);
            pnlChat.Controls.Add(lstChat);
            pnlChat.Controls.Add(txtMessage);
            pnlChat.Controls.Add(btnSend);

            btnStart.Text = "▶  OYUNU BAŞLAT";
            btnStart.Location = new Point(430, 480);
            btnStart.Size = new Size(500, 55);
            UITheme.StyleButton(
    btnStart,
    UITheme.Gold,
    Color.FromArgb(255, 210, 60)
);

            btnStart.ForeColor = Color.Black;

            btnStart.FlatAppearance.BorderSize = 0;
            
            
            btnStart.Font = new Font("Arial", 16, FontStyle.Bold);
            btnStart.Click += btnStart_Click;
            if (!isRoomOwner)
            {
                btnStart.Enabled = false;
                btnStart.Text = "ODA SAHİBİ BAŞLATIR";
                btnStart.BackColor = Color.Gray;
                btnStart.ForeColor = Color.White;
            }
            else
            {
                btnStart.Enabled = true;
                btnStart.Text = "▶  OYUNU BAŞLAT";
            }

            Controls.Add(btnBack);
            Controls.Add(lblTitle);
            Controls.Add(lblRoomInfo);
            Controls.Add(lblPlayerCount);
            Controls.Add(pnlPlayers);
            Controls.Add(pnlChat);
            Controls.Add(btnStart);
        }

        public void HandleRoomMessage(string message)
        {
            if (InvokeRequired)
            {
                Invoke(() => HandleRoomMessage(message));
                return;
            }

            if (activeGameForm != null && !activeGameForm.IsDisposed)
            {
                activeGameForm.HandleGameMessage(message);
                return;
            }

            if (message.StartsWith("ROOM_PLAYERS|"))
            {
                ShowPlayers(message.Substring(13));
            }
            else if (message.StartsWith("ROOM_CHAT|"))
            {
                string[] parts = message.Split('|');

                if (parts.Length >= 3)
                {
                    lstChat.Items.Add(parts[1] + ": " + parts[2]);

                    if (lstChat.Items.Count > 0)
                        lstChat.TopIndex = lstChat.Items.Count - 1;
                }
            }
            else if (message.StartsWith("GAME|"))
            {
                waitingAfterRepeat = false;

                OpenGameForm(message);

                _ = Task.Delay(200).ContinueWith(t =>
                {
                    if (InvokeRequired)
                    {
                        Invoke(() => waitingAfterRepeat = false);
                    }
                    else
                    {
                        waitingAfterRepeat = false;
                    }
                });
            }
            else if (message.StartsWith("HAND|") ||
         message.StartsWith("TOPCARD|") ||
         message.StartsWith("CURRENTCOLOR|") ||
         message.StartsWith("TURN|") ||
         message.StartsWith("DECKCOUNT|"))
            {
                if (waitingAfterRepeat && activeGameForm == null)
                    return;

                if (activeGameForm == null || activeGameForm.IsDisposed)
                {
                    OpenGameForm(message);
                }
                else
                {
                    activeGameForm.HandleGameMessage(message);
                }
            }
            else if (message.StartsWith("ERROR|"))
            {
                MessageBox.Show(message.Substring(6), "Hata");
            }
        }

        private void ShowPlayers(string playersText)
        {
            lstPlayers.Items.Clear();

            string[] players =
                playersText.Split(',', StringSplitOptions.RemoveEmptyEntries);

            int realPlayerCount = 0;

            foreach (string player in players)
            {
                if (player == "Boş Slot")
                {
                    lstPlayers.Items.Add("○ Boş Slot");
                }
                else
                {
                    realPlayerCount++;

                    string cleanName = player
                        .Replace("(Hazır)", "")
                        .Replace("(Bekliyor)", "")
                        .Trim();

                    if (player.Contains("(Hazır)"))
                        lstPlayers.Items.Add("● " + cleanName + "      Hazır");
                    else
                        lstPlayers.Items.Add("● " + cleanName + "      Bekliyor");
                }
            }

            lblPlayerCount.Text = realPlayerCount + " / " + maxPlayers + "\nOyuncu";
        }

        private async void btnSend_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text))
                return;

            await clientManager.Send("ROOM_CHAT|" + txtMessage.Text);

            txtMessage.Clear();
        }

        private async void btnReady_Click(object? sender, EventArgs e)
        {
            await clientManager.Send("ROOM_READY");

            btnReady.Text = "HAZIRSIN  ✓";
            btnReady.BackColor = Color.DarkGreen;
            btnReady.Enabled = false;
        }

        private async void btnStart_Click(object? sender, EventArgs e)
        {
            await clientManager.Send("ROOM_START");
        }

        

        private void ReturnToWaitingRoom()
        {
            activeGameForm = null;

            Show();
            WindowState = FormWindowState.Normal;
            BringToFront();
            Activate();

            btnReady.Enabled = true;
            btnReady.Text = "HAZIRIM ✓";
            UITheme.StyleButton(btnReady, UITheme.Green, UITheme.GreenHover);

            if (isRoomOwner)
            {
                btnStart.Enabled = true;
                btnStart.Text = "▶  OYUNU BAŞLAT";
                UITheme.StyleButton(btnStart, UITheme.Gold, Color.FromArgb(255, 210, 60));
                btnStart.ForeColor = Color.Black;
            }
            else
            {
                btnStart.Enabled = false;
                btnStart.Text = "ODA SAHİBİ BAŞLATIR";
                btnStart.BackColor = Color.Gray;
                btnStart.ForeColor = Color.White;
            }
        }

        private async void btnBack_Click(object? sender, EventArgs e)
        {
            await clientManager.Send("LEAVE_ROOM");
            Close();
        }

        private void OpenGameForm(string firstMessage)
        {
            waitingAfterRepeat = false;
            activeGameForm = new GameForm(playerName, clientManager, messageReceiver);

            GameForm currentGameForm = activeGameForm;

            currentGameForm.RepeatRequested += () =>
            {
                ReturnToWaitingRoom();
            };

            currentGameForm.FormClosed += (s, e) =>
            {
                if (!IsDisposed && currentGameForm.RepeatToRoomRequested)
                {
                    waitingAfterRepeat = true;
                    Show();
                    WindowState = FormWindowState.Normal;
                    BringToFront();
                    Activate();

                    btnReady.Enabled = true;
                    btnReady.Text = "HAZIRIM ✓";
                    btnReady.BackColor = Color.FromArgb(25, 170, 55);

                    if (isRoomOwner)
                    {
                        btnStart.Enabled = true;
                        btnStart.Text = "▶  OYUNU BAŞLAT";
                    }
                    else
                    {
                        btnStart.Enabled = false;
                        btnStart.Text = "ODA SAHİBİ BAŞLATIR";
                    }
                }

                activeGameForm = null;
            };

            currentGameForm.Show();

            Hide();

            currentGameForm.HandleGameMessage(firstMessage);
        }
    }
}