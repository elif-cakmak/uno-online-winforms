using UNO.Client.Network;

namespace UNO.Client.Forms
{
    public class LobbyForm : Form
    {
        private string playerName;

        private ClientManager clientManager = new ClientManager();
        private MessageReceiver messageReceiver = new MessageReceiver();
        private RoomForm? activeRoomForm = null;

        private Label lblUnoLogo = new Label();
        private Label lblTitle = new Label();
        private Panel pnlProfile = new Panel();
        private Label lblProfileIcon = new Label();
        private Label lblProfileName = new Label();
        private Label lblOnline = new Label();

        private Panel pnlRooms = new Panel();
        private Label lblRoomsTitle = new Label();
        private Panel pnlHeader = new Panel();
        private FlowLayoutPanel flowRooms = new FlowLayoutPanel();

        private Button btnRefresh = new Button();
        private Button btnCreateRoom = new Button();
        
        private Button btnRules = new Button();

        private Label lblInfo = new Label();
        private Label lblStatus = new Label();

        public LobbyForm(string playerName)
        {
            this.playerName = playerName;

            Text = "UNO Online - Lobi";
            Width = 1180;
            Height = 720;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(5, 12, 35);

            CreateUI();
        }

        private void CreateUI()
        {
            lblUnoLogo.Text = "UNO";
            lblUnoLogo.Font = new Font("Arial", 32, FontStyle.Bold | FontStyle.Italic);
            lblUnoLogo.ForeColor = Color.Gold;
            lblUnoLogo.BackColor = Color.FromArgb(180, 20, 20);
            lblUnoLogo.TextAlign = ContentAlignment.MiddleCenter;
            lblUnoLogo.Location = new Point(35, 35);
            lblUnoLogo.Size = new Size(150, 70);
            lblUnoLogo.BorderStyle = BorderStyle.FixedSingle;

            lblTitle.Text = "LOBİ";
            lblTitle.Font = new Font("Arial", 44, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(470, 40);
            lblTitle.Size = new Size(250, 70);

            pnlProfile.Location = new Point(820, 35);
            pnlProfile.Size = new Size(300, 90);
            pnlProfile.BackColor = Color.FromArgb(18, 23, 50);
            pnlProfile.BorderStyle = BorderStyle.FixedSingle;

            lblProfileIcon.Text = "👤";
            lblProfileIcon.Font = new Font("Arial", 28, FontStyle.Bold);
            lblProfileIcon.ForeColor = Color.White;
            lblProfileIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblProfileIcon.Location = new Point(15, 15);
            lblProfileIcon.Size = new Size(60, 60);

            lblProfileName.Text = playerName;
            lblProfileName.Font = new Font("Arial", 17, FontStyle.Bold);
            lblProfileName.ForeColor = Color.White;
            lblProfileName.Location = new Point(90, 18);
            lblProfileName.Size = new Size(170, 30);

            lblOnline.Text = "● Çevrimiçi";
            lblOnline.Font = new Font("Arial", 11, FontStyle.Bold);
            lblOnline.ForeColor = Color.LimeGreen;
            lblOnline.Location = new Point(92, 52);
            lblOnline.Size = new Size(160, 25);

            pnlProfile.Controls.Add(lblProfileIcon);
            pnlProfile.Controls.Add(lblProfileName);
            pnlProfile.Controls.Add(lblOnline);

            pnlRooms.Location = new Point(55, 160);
            pnlRooms.Size = new Size(790, 470);
            pnlRooms.BackColor = Color.FromArgb(9, 16, 38);
            pnlRooms.BorderStyle = BorderStyle.FixedSingle;

            lblRoomsTitle.Text = "KURULU ODALAR";
            lblRoomsTitle.Font = new Font("Arial", 22, FontStyle.Bold);
            lblRoomsTitle.ForeColor = Color.White;
            lblRoomsTitle.Location = new Point(35, 25);
            lblRoomsTitle.Size = new Size(350, 40);

            pnlHeader.Location = new Point(35, 85);
            pnlHeader.Size = new Size(720, 55);
            pnlHeader.BackColor = Color.FromArgb(23, 29, 55);
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;

            Label h1 = CreateHeaderLabel("ODA ADI", 25, 15, 220);
            Label h2 = CreateHeaderLabel("OYUNCU", 300, 15, 130);
            Label h3 = CreateHeaderLabel("DURUM", 465, 15, 130);

            pnlHeader.Controls.Add(h1);
            pnlHeader.Controls.Add(h2);
            pnlHeader.Controls.Add(h3);

            flowRooms.Location = new Point(35, 140);
            flowRooms.Size = new Size(720, 285);
            flowRooms.BackColor = Color.FromArgb(7, 13, 32);
            flowRooms.FlowDirection = FlowDirection.TopDown;
            flowRooms.WrapContents = false;
            flowRooms.AutoScroll = true;

            pnlRooms.Controls.Add(lblRoomsTitle);
            pnlRooms.Controls.Add(pnlHeader);
            pnlRooms.Controls.Add(flowRooms);

            btnRefresh.Text = "⟳  ODA YENİLE";
            btnRefresh.Font = new Font("Arial", 15, FontStyle.Bold);
            btnRefresh.Location = new Point(885, 245);
            btnRefresh.Size = new Size(235, 75);
            UITheme.StyleButton(btnRefresh, UITheme.Green, UITheme.GreenHover);
            btnRefresh.Click += btnRefresh_Click;

            btnCreateRoom.Text = "+  YENİ ODA\nKUR";
            btnCreateRoom.Font = new Font("Arial", 15, FontStyle.Bold);
            btnCreateRoom.Location = new Point(885, 350);
            btnCreateRoom.Size = new Size(235, 85);
            UITheme.StyleButton(btnCreateRoom, UITheme.Blue, UITheme.BlueHover);
            btnCreateRoom.Click += btnCreateRoom_Click;

            

            btnRules.Text = "📖  KURALLAR";

            btnRules.Font = new Font("Arial", 15, FontStyle.Bold);

            btnRules.Location = new Point(885, 560);

            btnRules.Size = new Size(235, 70);

            UITheme.StyleButton(btnRules, UITheme.Purple, UITheme.PurpleHover);

            btnRules.Click += btnRules_Click;

            lblInfo.Text = "ⓘ  Bir odaya katılmak için KATIL butonuna tıklayın.";
            lblInfo.Font = new Font("Arial", 12, FontStyle.Bold);
            lblInfo.ForeColor = Color.LightGray;
            lblInfo.Location = new Point(70, 645);
            lblInfo.Size = new Size(600, 30);

            lblStatus.Text = "Sunucu bağlantısı bekleniyor...";
            lblStatus.Font = new Font("Arial", 9, FontStyle.Bold);
            lblStatus.ForeColor = Color.LightGray;
            lblStatus.Location = new Point(720, 645);
            lblStatus.Size = new Size(400, 25);
            lblStatus.TextAlign = ContentAlignment.MiddleRight;

            Controls.Add(lblUnoLogo);
            Controls.Add(lblTitle);
            Controls.Add(pnlProfile);
            Controls.Add(pnlRooms);
            Controls.Add(btnRefresh);
            Controls.Add(btnCreateRoom);
            
            Controls.Add(btnRules);
            Controls.Add(lblInfo);
            Controls.Add(lblStatus);

            Shown += LobbyForm_Shown;
        }

        private Label CreateHeaderLabel(string text, int x, int y, int width)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Arial", 13, FontStyle.Bold);
            label.ForeColor = Color.LightGray;
            label.Location = new Point(x, y);
            label.Size = new Size(width, 30);
            return label;
        }

        private async void LobbyForm_Shown(object? sender, EventArgs e)
        {
            bool connected = await clientManager.Connect();

            if (!connected)
            {
                lblStatus.Text = "Sunucuya bağlanılamadı.";
                return;
            }

            lblStatus.Text = "Sunucuya bağlandı.";

            await clientManager.Send("JOIN|" + playerName);
            await clientManager.Send("LIST_ROOMS");

            var stream = clientManager.GetStream();

            if (stream != null)
            {
                _ = Task.Run(() =>
                    messageReceiver.Receive(stream, HandleServerMessage)
                );
            }
        }

        private void HandleServerMessage(string message)
        {
            if (InvokeRequired)
            {
                Invoke(() => HandleServerMessage(message));
                return;
            }

            if (activeRoomForm != null && !activeRoomForm.IsDisposed)
            {
                activeRoomForm.HandleRoomMessage(message);
            }

            if (message.StartsWith("ROOM_LIST|"))
            {
                LoadRooms(message.Substring(10));
            }
            else if (message.StartsWith("ROOM_JOINED|"))
            {
                string[] parts = message.Split('|');

                if (parts.Length >= 5)
                {
                    int roomId = int.Parse(parts[1]);
                    string roomName = parts[2];
                    int maxPlayers = int.Parse(parts[3]);
                    bool isOwner = parts[4] == "OWNER";

                    activeRoomForm = new RoomForm(
    playerName,
    clientManager,
    messageReceiver,
    roomId,
    roomName,
    maxPlayers,
    this,
    isOwner
);

                    activeRoomForm.Show();
                    Hide();
                }
            }
            else if (message.StartsWith("LEFT_ROOM"))
            {
                Show();
                activeRoomForm = null;
                _ = clientManager.Send("LIST_ROOMS");
            }
            else if (message.StartsWith("SERVER|"))
            {
                lblStatus.Text = message.Substring(7);
            }
            else if (message.StartsWith("ERROR|"))
            {
                MessageBox.Show(message.Substring(6), "Hata");
            }
        }

        private void LoadRooms(string roomText)
        {
            flowRooms.Controls.Clear();

            if (string.IsNullOrWhiteSpace(roomText))
            {
                Label empty = new Label();
                empty.Text = "Henüz oda yok.";
                empty.Font = new Font("Arial", 18, FontStyle.Bold);
                empty.ForeColor = Color.LightGray;
                empty.TextAlign = ContentAlignment.MiddleCenter;
                empty.Size = new Size(690, 90);

                flowRooms.Controls.Add(empty);
                lblStatus.Text = "Henüz oda yok. Yeni oda kurabilirsiniz.";
                return;
            }

            string[] rooms = roomText.Split(',', StringSplitOptions.RemoveEmptyEntries);

            foreach (string room in rooms)
            {
                string[] parts = room.Split(';');

                if (parts.Length >= 4)
                {
                    int id = int.Parse(parts[0]);
                    string roomName = parts[1];
                    string players = parts[2];
                    string status = parts[3];

                    Panel row = CreateRoomRow(id, roomName, players, status);
                    flowRooms.Controls.Add(row);
                }
            }

            lblStatus.Text = "Oda listesi güncellendi.";
        }

        private Panel CreateRoomRow(int roomId, string roomName, string players, string status)
        {
            Panel row = new Panel();
            row.Size = new Size(700, 65);
            row.Margin = new Padding(0, 0, 0, 8);
            row.BackColor = Color.FromArgb(8, 15, 35);
            row.BorderStyle = BorderStyle.FixedSingle;

            Label lblName = new Label();
            lblName.Text = roomName;
            lblName.Font = new Font("Arial", 15, FontStyle.Bold);
            lblName.ForeColor = Color.White;
            lblName.Location = new Point(30, 18);
            lblName.Size = new Size(240, 30);

            Label lblPlayers = new Label();
            lblPlayers.Text = players.Replace("/", " / ");
            lblPlayers.Font = new Font("Arial", 15, FontStyle.Bold);
            lblPlayers.ForeColor = Color.White;
            lblPlayers.Location = new Point(320, 18);
            lblPlayers.Size = new Size(120, 30);

            Label lblStatusRow = new Label();
            lblStatusRow.Text = status;
            lblStatusRow.Font = new Font("Arial", 14, FontStyle.Bold);
            lblStatusRow.ForeColor = status == "Oyunda" ? Color.Orange : Color.LightGray;
            lblStatusRow.Location = new Point(480, 18);
            lblStatusRow.Size = new Size(120, 30);

            Button btnJoin = new Button();
            btnJoin.Text = "KATIL";
            btnJoin.Font = new Font("Arial", 12, FontStyle.Bold);
            btnJoin.Location = new Point(600, 13);
            btnJoin.Size = new Size(85, 38);
            if (status == "Oyunda")
            {
                UITheme.StyleButton(btnJoin, Color.DimGray, Color.DimGray);
            }
            else
            {
                UITheme.StyleButton(btnJoin, UITheme.Green, UITheme.GreenHover);
            }
            btnJoin.Enabled = status != "Oyunda";

            

            btnJoin.Click += async (s, e) =>
            {
                await clientManager.Send("JOIN_ROOM|" + roomId);
            };

            row.Controls.Add(lblName);
            row.Controls.Add(lblPlayers);
            row.Controls.Add(lblStatusRow);
            row.Controls.Add(btnJoin);

            return row;
        }

        private async void btnRefresh_Click(object? sender, EventArgs e)
        {
            await clientManager.Send("LIST_ROOMS");
        }

        private async void btnCreateRoom_Click(object? sender, EventArgs e)
        {
            CreateRoomDialog dialog = new CreateRoomDialog(playerName);

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                await clientManager.Send("CREATE_ROOM|" + dialog.RoomName + "|" + dialog.MaxPlayers);
            }
        }

       

        private void btnRules_Click(object? sender, EventArgs e)
        {
            RulesForm rulesForm = new RulesForm();

            rulesForm.ShowDialog();
        }
    }
}