using UNO.Shared.Models;

namespace UNO.Shared.Logic
{
    public class TurnManager
    {
        public void NextTurn(GameState gameState)
        {
            int playerCount = gameState.Players.Count;

            gameState.CurrentPlayerIndex =
                (gameState.CurrentPlayerIndex + gameState.Direction) % playerCount;

            if (gameState.CurrentPlayerIndex < 0)
            {
                gameState.CurrentPlayerIndex += playerCount;
            }
        }

        public void ReverseDirection(GameState gameState)
        {
            gameState.Direction *= -1;
        }

        public void SkipNextPlayer(GameState gameState)
        {
            NextTurn(gameState);
            NextTurn(gameState);
        }
    }
}