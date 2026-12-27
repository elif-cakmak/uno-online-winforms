namespace UNO.Client.Forms
{
    public class ProfileForm : Form
    {
        private Label lblTitle = new Label();
        private Label lblName = new Label();
        private Label lblStats = new Label();
        private Button btnClose = new Button();
        private Panel cardPanel = new Panel();

        public ProfileForm()
        {
            Text = "Oyuncu Profili";
            Width = 560;
            Height = 520;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(18, 20, 40);

            CreateUI();
            LoadProfile();
        }

        private void CreateUI()
        {
            lblTitle.Text = "OYUNCU PROFİLİ";
            lblTitle.Font = new Font("Arial", 24, FontStyle.Bold);
            lblTitle.ForeColor = Color.Gold;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(50, 25);
            lblTitle.Size = new Size(450, 50);

            cardPanel.Location = new Point(55, 95);
            cardPanel.Size = new Size(440, 300);
            cardPanel.BackColor = Color.FromArgb(30, 35, 65);
            cardPanel.BorderStyle = BorderStyle.FixedSingle;

            lblName.Font = new Font("Arial", 18, FontStyle.Bold);
            lblName.ForeColor = Color.White;
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            lblName.Location = new Point(30, 25);
            lblName.Size = new Size(380, 40);

            lblStats.Font = new Font("Arial", 12, FontStyle.Bold);
            lblStats.ForeColor = Color.LightGray;
            lblStats.Location = new Point(70, 85);
            lblStats.Size = new Size(320, 190);

            btnClose.Text = "KAPAT";
            btnClose.Font = new Font("Arial", 12, FontStyle.Bold);
            btnClose.BackColor = Color.FromArgb(180, 30, 30);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Location = new Point(190, 415);
            btnClose.Size = new Size(170, 45);
            btnClose.Click += (s, e) => Close();

            cardPanel.Controls.Add(lblName);
            cardPanel.Controls.Add(lblStats);

            Controls.Add(lblTitle);
            Controls.Add(cardPanel);
            Controls.Add(btnClose);
        }

        private void LoadProfile()
        {
            PlayerProfile profile = ProfileStore.CurrentProfile;

            lblName.Text = "👤 " + profile.PlayerName;

            lblStats.Text =
                "Oynanan Oyun: " + profile.PlayedGames + "\n\n" +
                "Kazanılan Oyun: " + profile.WonGames + "\n\n" +
                "Kazanma Oranı: %" + profile.WinRate + "\n\n" +
                "Toplam Puan: " + profile.TotalScore + "\n\n" +
                "Son Oyun Puanı: " + profile.LastGameScore;
        }
    }
}