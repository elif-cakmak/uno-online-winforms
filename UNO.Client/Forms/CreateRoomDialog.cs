namespace UNO.Client.Forms
{
    public class CreateRoomDialog : Form
    {
        private TextBox txtRoomName = new TextBox();
        private ComboBox cmbMaxPlayers = new ComboBox();

        private Button btnOk = new Button();
        private Button btnCancel = new Button();

        public string RoomName { get; private set; } = "Yeni Oda";
        public int MaxPlayers { get; private set; } = 4;

        public CreateRoomDialog(string playerName)
        {
            Text = "Yeni Oda Kur";
            Width = 360;
            Height = 260;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(18, 20, 40);

            Label lblTitle = new Label();
            lblTitle.Text = "YENİ ODA KUR";
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.Gold;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(50, 20);
            lblTitle.Size = new Size(250, 30);

            Label lblName = new Label();
            lblName.Text = "Oda Adı:";
            lblName.ForeColor = Color.White;
            lblName.Location = new Point(40, 70);
            lblName.Size = new Size(100, 25);

            txtRoomName.Text = playerName + " Odası";
            txtRoomName.Location = new Point(140, 68);
            txtRoomName.Size = new Size(160, 27);

            Label lblMax = new Label();
            lblMax.Text = "Oyuncu Sayısı:";
            lblMax.ForeColor = Color.White;
            lblMax.Location = new Point(40, 110);
            lblMax.Size = new Size(100, 25);

            cmbMaxPlayers.Location = new Point(140, 108);
            cmbMaxPlayers.Size = new Size(160, 27);
            cmbMaxPlayers.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMaxPlayers.Items.Add("2 Kişilik");
            cmbMaxPlayers.Items.Add("3 Kişilik");
            cmbMaxPlayers.Items.Add("4 Kişilik");
            cmbMaxPlayers.SelectedIndex = 2;

            btnOk.Text = "OLUŞTUR";
            btnOk.Location = new Point(65, 165);
            btnOk.Size = new Size(100, 35);
            btnOk.BackColor = Color.ForestGreen;
            btnOk.ForeColor = Color.White;
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.Click += btnOk_Click;

            btnCancel.Text = "İPTAL";
            btnCancel.Location = new Point(185, 165);
            btnCancel.Size = new Size(100, 35);
            btnCancel.BackColor = Color.FromArgb(160, 30, 30);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;

            Controls.Add(lblTitle);
            Controls.Add(lblName);
            Controls.Add(txtRoomName);
            Controls.Add(lblMax);
            Controls.Add(cmbMaxPlayers);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            RoomName = txtRoomName.Text.Trim();

            if (string.IsNullOrWhiteSpace(RoomName))
            {
                MessageBox.Show("Oda adı boş olamaz.");
                return;
            }

            MaxPlayers = cmbMaxPlayers.SelectedIndex + 2;

            DialogResult = DialogResult.OK;
        }
    }
}