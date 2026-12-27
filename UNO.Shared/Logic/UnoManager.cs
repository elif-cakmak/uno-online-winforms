using UNO.Shared.Models;

namespace UNO.Shared.Logic
{
    public class UnoManager
    {
        public bool CanSayUno(Player player)
        {
            return player.Hand.Count == 1;
        }

        public void SayUno(Player player)
        {
            if (CanSayUno(player))
            {
                player.SaidUno = true;
            }
        }

        public bool CheckUnoPenalty(Player player)
        {
            return player.Hand.Count == 1 && !player.SaidUno;
        }
    }
}