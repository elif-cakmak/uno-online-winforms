namespace UNO.Client.Forms
{
    public class RulesForm : Form
    {
        private Label lblTitle = new Label();
        private FlowLayoutPanel flowRules = new FlowLayoutPanel();
        private Button btnClose = new Button();

        public RulesForm()
        {
            Text = "UNO Online - Kurallar";

            Width = 920;
            Height = 680;

            StartPosition = FormStartPosition.CenterParent;

            BackColor = Color.FromArgb(10, 14, 35);

            FormBorderStyle = FormBorderStyle.FixedSingle;

            MaximizeBox = false;

            CreateUI();
        }

        private void CreateUI()
        {
            lblTitle.Text = "OYUN KURALLARI";
            lblTitle.Font = new Font("Arial", 30, FontStyle.Bold);
            lblTitle.ForeColor = Color.Gold;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(180, 25);
            lblTitle.Size = new Size(540, 55);

            flowRules.Location = new Point(45, 95);
            flowRules.Size = new Size(810, 480);
            flowRules.BackColor = Color.FromArgb(10, 14, 35);
            flowRules.AutoScroll = true;
            flowRules.FlowDirection = FlowDirection.TopDown;
            flowRules.WrapContents = false;

            AddRuleCard("🎮 GENEL OYUN MANTIĞI",
                "Amaç elindeki tüm kartları ilk bitiren oyuncu olmaktır.\n\n" +
                "Sırası gelen oyuncu ortadaki karta uygun kart atar.\n\n" +
                "Uygun kart: aynı renk, aynı sayı veya özel kart olabilir.",
                Color.RoyalBlue);

            AddRuleCard("🃏 ÖZEL KARTLAR",
                "+2 Kart: Sonraki oyuncu 2 kart çeker ve sırası geçer.\n\n" +
                "Pas: Sonraki oyuncunun sırası atlanır.\n\n" +
                "Yön Değiştir: Oyunun dönüş yönünü değiştirir.\n\n" +
                "Wild: Oyuncu yeni rengi seçer.\n\n" +
                "Wild +4: Oyuncu renk seçer, sonraki oyuncu 4 kart çeker.",
                Color.MediumPurple);

            AddRuleCard("⚠ UNO KURALI",
                "Elinde 1 kart kalan oyuncu UNO demelidir.\n\n" +
                "UNO demek için 5 saniye hakkı vardır.\n\n" +
                "UNO demezse oyuncuya +2 kart ceza verilir.",
                Color.OrangeRed);

            AddRuleCard("⏱ SÜRE SİSTEMİ",
                "Her oyuncunun hamle yapmak için 30 saniyesi vardır.\n\n" +
                "Süre biterse oyuncu otomatik 1 kart çeker.\n\n" +
                "Sonra sıra diğer oyuncuya geçer.",
                Color.SeaGreen);

            AddRuleCard("🏆 PUANLAMA",
                "Kartını ilk bitiren oyuncu oyunu kazanır.\n\n" +
                "Diğer oyuncular elde kalan kart puanlarına göre sıralanır.\n\n" +
                "Elde kalan puanı az olan oyuncu daha üst sırada yer alır.",
                Color.Goldenrod);

            AddRuleCard("🌐 ONLINE ODA SİSTEMİ",
                "Oyuncular lobi ekranından oda kurabilir veya mevcut odaya katılabilir.\n\n" +
                "Oyunun başlaması için en az 2 oyuncu gerekir.\n\n" +
                "Tüm oyuncular hazır olduktan sonra oyun başlatılır.",
                Color.Teal);

            btnClose.Text = "KAPAT";
            btnClose.Font = new Font("Arial", 13, FontStyle.Bold);
            btnClose.BackColor = Color.FromArgb(190, 30, 30);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Location = new Point(360, 595);
            btnClose.Size = new Size(180, 42);
            btnClose.Click += btnClose_Click;

            Controls.Add(lblTitle);
            Controls.Add(flowRules);
            Controls.Add(btnClose);
        }

        private void AddRuleCard(string title, string content, Color accentColor)
        {
            Panel card = new Panel();
            card.Size = new Size(760, 185);
            card.Margin = new Padding(15, 10, 15, 10);
            card.BackColor = Color.FromArgb(22, 27, 55);
            card.BorderStyle = BorderStyle.FixedSingle;

            Panel accent = new Panel();
            accent.Location = new Point(0, 0);
            accent.Size = new Size(8, 185);
            accent.BackColor = accentColor;

            Label lblHeader = new Label();
            lblHeader.Text = title;
            lblHeader.Font = new Font("Arial", 15, FontStyle.Bold);
            lblHeader.ForeColor = Color.Gold;
            lblHeader.Location = new Point(25, 15);
            lblHeader.Size = new Size(700, 30);

            Label lblContent = new Label();
            lblContent.Text = content;
            lblContent.Font = new Font("Arial", 11, FontStyle.Bold);
            lblContent.ForeColor = Color.White;
            lblContent.Location = new Point(25, 55);
            lblContent.Size = new Size(700, 115);

            card.Controls.Add(accent);
            card.Controls.Add(lblHeader);
            card.Controls.Add(lblContent);

            flowRules.Controls.Add(card);
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}