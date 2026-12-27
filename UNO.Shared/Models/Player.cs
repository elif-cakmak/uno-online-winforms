namespace UNO.Shared.Models
{
    public class Player
    {
        public int Id { get; set; }

        public string Username { get; set; } = "";

        public List<Card> Hand { get; set; } = new List<Card>();

        public bool IsReady { get; set; }

        public int Score { get; set; }

        public bool SaidUno { get; set; }
    }
}