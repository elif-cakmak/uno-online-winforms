namespace UNO.Client.Forms
{
    public class LoginForm : Form
    {
        private Label lblTitle = new Label();
        private Label lblSubtitle = new Label();
        private Panel pnlCard = new Panel();
        private Label lblName = new Label();
        private TextBox txtPlayerName = new TextBox();
        private Button btnLogin = new Button();
        private Button btnRules = new Button();
        private Label lblStatus = new Label();

        public LoginForm()
        {
            Text = "UNO Online - Giriş";
            Width = 820;
            Height = 560;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UITheme.Background;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            CreateUI();
        }

        private void CreateUI()
        {
            Label card1 = UITheme.CreateDecorCard("UNO", new Point(45, 340), Color.FromArgb(160, 20, 25));
            Label card2 = UITheme.CreateDecorCard("+4", new Point(675, 80), Color.Black);

            Controls.Add(card1);
            Controls.Add(card2);

            lblTitle.Text = "UNO ONLINE";
            lblTitle.Font = new Font("Arial", 42, FontStyle.Bold);
            lblTitle.ForeColor = UITheme.Gold;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(120, 55);
            lblTitle.Size = new Size(580, 70);

            lblSubtitle.Text = "Çevrimiçi kart oyununa hoş geldin";
            lblSubtitle.Font = new Font("Arial", 13, FontStyle.Bold);
            lblSubtitle.ForeColor = Color.LightGray;
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            lblSubtitle.Location = new Point(120, 125);
            lblSubtitle.Size = new Size(580, 30);

            pnlCard.Location = new Point(235, 190);
            pnlCard.Size = new Size(350, 255);
            pnlCard.BackColor = UITheme.Panel;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;

            lblName.Text = "Oyuncu Adı";
            lblName.Font = new Font("Arial", 13, FontStyle.Bold);
            lblName.ForeColor = Color.White;
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            lblName.Location = new Point(45, 25);
            lblName.Size = new Size(260, 30);

            txtPlayerName.PlaceholderText = "Oyuncu adınızı girin...";
            txtPlayerName.Font = new Font("Arial", 11);
            txtPlayerName.Location = new Point(50, 70);
            txtPlayerName.Size = new Size(250, 30);

            btnLogin.Text = "OYUNA GİRİŞ YAP";
            btnLogin.Font = new Font("Arial", 13, FontStyle.Bold);
            btnLogin.Location = new Point(50, 115);
            btnLogin.Size = new Size(250, 45);
            btnLogin.Click += btnLogin_Click;
            UITheme.StyleButton(btnLogin, UITheme.Red, UITheme.RedHover);

            lblStatus.Text = "● Sunucuya bağlanmaya hazır";
            lblStatus.Font = new Font("Arial", 9, FontStyle.Bold);
            lblStatus.ForeColor = Color.LightGreen;
            lblStatus.Location = new Point(65, 175);
            lblStatus.Size = new Size(240, 25);

            btnRules.Text = "📖 KURALLAR";
            btnRules.Font = new Font("Arial", 10, FontStyle.Bold);
            btnRules.Location = new Point(105, 210);
            btnRules.Size = new Size(140, 32);
            btnRules.Click += btnRules_Click;
            UITheme.StyleButton(btnRules, UITheme.Purple, UITheme.PurpleHover);

            pnlCard.Controls.Add(lblName);
            pnlCard.Controls.Add(txtPlayerName);
            pnlCard.Controls.Add(btnLogin);
            pnlCard.Controls.Add(lblStatus);
            pnlCard.Controls.Add(btnRules);

            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(pnlCard);

            pnlCard.BringToFront();
            lblTitle.BringToFront();
            lblSubtitle.BringToFront();
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string playerName = txtPlayerName.Text.Trim();

            if (string.IsNullOrWhiteSpace(playerName))
            {
                MessageBox.Show("Lütfen oyuncu adı gir.");
                return;
            }

            LobbyForm lobbyForm = new LobbyForm(playerName);
            lobbyForm.Show();

            Hide();
        }

        private void btnRules_Click(object? sender, EventArgs e)
        {
            RulesForm rulesForm = new RulesForm();
            rulesForm.ShowDialog();
        }
    }
}