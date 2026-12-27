namespace UNO.Client.Forms
{
    public class ResultForm : Form
    {
        private string winnerName;
        private List<string> rankingLines;

        public bool GoLobby { get; private set; } = false;

        private Label lblTitle = new Label();
        private Label lblCup = new Label();
        private Label lblWinner = new Label();

        private Panel pnlRanking = new Panel();
        private ListBox lstRanking = new ListBox();

        private Button btnLobby = new Button();
        private Button btnReplay = new Button();

        public ResultForm(string winnerName, List<string> rankingLines)
        {
            this.winnerName = winnerName.Replace("Kazanan:", "").Trim();
            this.rankingLines = rankingLines;

            Text = "UNO Online - Oyun Sonu";
            Width = 760;
            Height = 520;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(15, 18, 38);

            CreateUI();
            LoadResults();
        }

        private void CreateUI()
        {
            lblTitle.Text = "OYUN BİTTİ!";
            lblTitle.Font = new Font("Arial", 30, FontStyle.Bold);
            lblTitle.ForeColor = Color.Gold;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(190, 30);
            lblTitle.Size = new Size(380, 55);

            lblCup.Text = "🏆";
            lblCup.Font = new Font("Arial", 42, FontStyle.Bold);
            lblCup.TextAlign = ContentAlignment.MiddleCenter;
            lblCup.Location = new Point(210, 95);
            lblCup.Size = new Size(90, 80);

            lblWinner.Text = winnerName + "\nKAZANAN!";
            lblWinner.Font = new Font("Arial", 17, FontStyle.Bold);
            lblWinner.ForeColor = Color.White;
            lblWinner.TextAlign = ContentAlignment.MiddleLeft;
            lblWinner.Location = new Point(320, 108);
            lblWinner.Size = new Size(260, 70);

            pnlRanking.Location = new Point(150, 195);
            pnlRanking.Size = new Size(460, 190);
            pnlRanking.BackColor = Color.FromArgb(30, 35, 65);
            pnlRanking.BorderStyle = BorderStyle.FixedSingle;

            lstRanking.Location = new Point(15, 15);
            lstRanking.Size = new Size(430, 160);
            lstRanking.BackColor = Color.FromArgb(30, 35, 65);
            lstRanking.ForeColor = Color.White;
            lstRanking.Font = new Font("Arial", 13, FontStyle.Bold);
            lstRanking.BorderStyle = BorderStyle.None;

            btnLobby.Text = "🏠 LOBİYE DÖN";
            btnLobby.Font = new Font("Arial", 12, FontStyle.Bold);
            btnLobby.BackColor = Color.RoyalBlue;
            btnLobby.ForeColor = Color.White;
            btnLobby.FlatStyle = FlatStyle.Flat;
            btnLobby.Location = new Point(175, 415);
            btnLobby.Size = new Size(180, 45);
            btnLobby.Click += btnLobby_Click;

            btnReplay.Text = "↻ TEKRAR OYNA";
            btnReplay.Font = new Font("Arial", 12, FontStyle.Bold);
            btnReplay.BackColor = Color.Goldenrod;
            btnReplay.ForeColor = Color.White;
            btnReplay.FlatStyle = FlatStyle.Flat;
            btnReplay.Location = new Point(390, 415);
            btnReplay.Size = new Size(180, 45);
            btnReplay.Click += btnReplay_Click;

            pnlRanking.Controls.Add(lstRanking);

            Controls.Add(lblTitle);
            Controls.Add(lblCup);
            Controls.Add(lblWinner);
            Controls.Add(pnlRanking);
            Controls.Add(btnLobby);
            Controls.Add(btnReplay);
        }

        private void LoadResults()
        {
            lstRanking.Items.Clear();

            foreach (string line in rankingLines)
            {
                lstRanking.Items.Add(line);
            }
        }

        private void btnLobby_Click(object? sender, EventArgs e)
        {
            GoLobby = true;
            Close();
        }

        private void btnReplay_Click(object? sender, EventArgs e)
        {
            GoLobby = false;
            Close();
        }
    }
}