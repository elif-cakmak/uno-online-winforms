using UNO.Shared.Enums;
using UNO.Shared.Models;

namespace UNO.Shared.Logic
{
    public class RuleEngine
    {
        public bool IsValidMove(Card selectedCard, Card topCard, CardColor currentColor)
        {
            if (selectedCard.Value == CardValue.Wild ||
                selectedCard.Value == CardValue.WildDrawFour)
                return true;

            if (selectedCard.Color == currentColor)
                return true;

            if (selectedCard.Color == topCard.Color)
                return true;

            if (selectedCard.Value == topCard.Value)
                return true;

            return false;
        }

        public void PlayCard(Player player, Card selectedCard)
        {
            if (player.Hand.Contains(selectedCard))
            {
                player.Hand.Remove(selectedCard);
            }
        }
    }
}