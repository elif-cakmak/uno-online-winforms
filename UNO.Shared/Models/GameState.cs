using UNO.Shared.Enums;

namespace UNO.Shared.Models
{
    public class GameState
    {
        public List<Player> Players { get; set; } = new List<Player>();

        public Card TopCard { get; set; } = new Card();

        public CardColor CurrentColor { get; set; }

        public int CurrentPlayerIndex { get; set; }

        public int Direction { get; set; } = 1;

        public bool IsGameStarted { get; set; }

        public List<Card> DiscardPile { get; set; } = new List<Card>();
    }
}