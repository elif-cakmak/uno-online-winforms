namespace UNO.Client
{
    public static class UITheme
    {
        public static Color Background = Color.FromArgb(8, 12, 32);
        public static Color Panel = Color.FromArgb(22, 27, 55);
        public static Color PanelDark = Color.FromArgb(12, 18, 40);

        public static Color Red = Color.FromArgb(220, 30, 30);
        public static Color RedHover = Color.FromArgb(255, 55, 55);

        public static Color Blue = Color.FromArgb(0, 95, 220);
        public static Color BlueHover = Color.FromArgb(25, 125, 255);

        public static Color Green = Color.FromArgb(20, 155, 45);
        public static Color GreenHover = Color.FromArgb(35, 190, 65);

        public static Color Purple = Color.FromArgb(140, 40, 180);
        public static Color PurpleHover = Color.FromArgb(170, 65, 210);

        public static Color Gold = Color.Gold;

        public static void StyleButton(Button btn, Color normal, Color hover)
        {
            btn.BackColor = normal;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;

            btn.MouseEnter += (s, e) => btn.BackColor = hover;
            btn.MouseLeave += (s, e) => btn.BackColor = normal;
        }

        public static Label CreateDecorCard(string text, Point location, Color color)
        {
            Label card = new Label();

            card.Text = text;
            card.Font = new Font("Arial", 18, FontStyle.Bold | FontStyle.Italic);
            card.ForeColor = Color.Gold;
            card.BackColor = color;
            card.TextAlign = ContentAlignment.MiddleCenter;
            card.Location = location;
            card.Size = new Size(90, 125);
            card.BorderStyle = BorderStyle.FixedSingle;

            return card;
        }
    }
}