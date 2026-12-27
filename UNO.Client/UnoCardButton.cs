namespace UNO.Client
{
    public class UnoCardButton : Button
    {
        public string CardText { get; set; } = "";

        public UnoCardButton(string cardText)
        {
            CardText = cardText;
            Text = "";
            Size = new Size(90, 130);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Color cardColor = GetCardColor();
            bool isWildCard = CardText.StartsWith("Wild");

            using Brush bgBrush = new SolidBrush(cardColor);
            using Pen borderPen = new Pen(Color.White, 4);

            Rectangle rect = new Rectangle(3, 3, Width - 6, Height - 6);

            if (isWildCard)
            {
                g.FillRoundedRectangle(Brushes.Black, rect, 16);

                Rectangle colorArea = new Rectangle(18, 32, Width - 36, Height - 64);

                g.FillPie(Brushes.Red, colorArea, 180, 90);
                g.FillPie(Brushes.Gold, colorArea, 270, 90);
                g.FillPie(Brushes.Green, colorArea, 0, 90);
                g.FillPie(Brushes.Blue, colorArea, 90, 90);
            }
            else
            {
                g.FillRoundedRectangle(bgBrush, rect, 16);
            }

            g.DrawRoundedRectangle(borderPen, rect, 16);

            if (isWildCard)
            {
                using Font wildFont = new Font("Arial", 13, FontStyle.Bold);
                using Brush wildBrush = new SolidBrush(Color.White);

                StringFormat wildCenter = new StringFormat();
                wildCenter.Alignment = StringAlignment.Center;
                wildCenter.LineAlignment = StringAlignment.Center;

                g.DrawString(GetCardValue(), wildFont, wildBrush, rect, wildCenter);
                return;
            }

            using Brush ovalBrush = new SolidBrush(Color.White);
            Rectangle oval = new Rectangle(15, 35, Width - 30, 55);
            g.FillEllipse(ovalBrush, oval);

            string value = GetCardValue();

            using Font bigFont = new Font("Arial", 20, FontStyle.Bold);
            using Font smallFont = new Font("Arial", 9, FontStyle.Bold);

            Color textColor = cardColor == Color.Gold ? Color.Black : cardColor;

            using Brush textBrush = new SolidBrush(textColor);

            StringFormat center = new StringFormat();
            center.Alignment = StringAlignment.Center;
            center.LineAlignment = StringAlignment.Center;

            g.DrawString(value, bigFont, textBrush, oval, center);

            using Brush cornerBrush = new SolidBrush(Color.White);

            g.DrawString(value, smallFont, cornerBrush, new PointF(8, 8));
            g.DrawString(value, smallFont, cornerBrush, new PointF(Width - 35, Height - 25));
        }

        private Color GetCardColor()
        {
            if (CardText.StartsWith("Red"))
                return Color.FromArgb(220, 30, 30);

            if (CardText.StartsWith("Blue"))
                return Color.FromArgb(20, 90, 220);

            if (CardText.StartsWith("Green"))
                return Color.FromArgb(20, 150, 70);

            if (CardText.StartsWith("Yellow"))
                return Color.Gold;

            return Color.Black;
        }

        private string GetCardValue()
        {
            if (!CardText.Contains("-"))
                return CardText;

            string value = CardText.Split('-')[1];

            return value switch
            {
                "DrawTwo" => "+2",
                "WildDrawFour" => "+4",
                "Reverse" => "↺",
                "Skip" => "⊘",
                "Wild" => "WILD",
                "Zero" => "0",
                "One" => "1",
                "Two" => "2",
                "Three" => "3",
                "Four" => "4",
                "Five" => "5",
                "Six" => "6",
                "Seven" => "7",
                "Eight" => "8",
                "Nine" => "9",
                _ => value
            };
        }
    }

    public static class GraphicsExtensions
    {
        public static void FillRoundedRectangle(this Graphics g, Brush brush, Rectangle bounds, int radius)
        {
            using var path = RoundedRect(bounds, radius);
            g.FillPath(brush, path);
        }

        public static void DrawRoundedRectangle(this Graphics g, Pen pen, Rectangle bounds, int radius)
        {
            using var path = RoundedRect(bounds, radius);
            g.DrawPath(pen, path);
        }

        private static System.Drawing.Drawing2D.GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            var path = new System.Drawing.Drawing2D.GraphicsPath();

            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }
    }
}