using UNO.Shared.Enums;
using UNO.Shared.Models;
using System.Linq;

namespace UNO.Shared.Logic
{
    public class ScoreManager
    {
        public int CalculateScore(Player player)
        {
            int totalScore = 0;

            foreach (Card card in player.Hand)
            {
                if (card.Value == CardValue.Skip ||
                    card.Value == CardValue.Reverse ||
                    card.Value == CardValue.DrawTwo)
                {
                    totalScore += 20;
                }
                else if (card.Value == CardValue.Wild ||
                         card.Value == CardValue.WildDrawFour)
                {
                    totalScore += 50;
                }
                else
                {
                    switch (card.Value)
                    {
                        case CardValue.Zero:
                            totalScore += 0;
                            break;

                        case CardValue.One:
                            totalScore += 1;
                            break;

                        case CardValue.Two:
                            totalScore += 2;
                            break;

                        case CardValue.Three:
                            totalScore += 3;
                            break;

                        case CardValue.Four:
                            totalScore += 4;
                            break;

                        case CardValue.Five:
                            totalScore += 5;
                            break;

                        case CardValue.Six:
                            totalScore += 6;
                            break;

                        case CardValue.Seven:
                            totalScore += 7;
                            break;

                        case CardValue.Eight:
                            totalScore += 8;
                            break;

                        case CardValue.Nine:
                            totalScore += 9;
                            break;
                    }
                }
            }

            return totalScore;
        }

        public List<Player> GetRanking(List<Player> players)
        {
            foreach (Player player in players)
            {
                player.Score = CalculateScore(player);
            }

            return players.OrderBy(p => p.Score).ToList();
        }
    }
}