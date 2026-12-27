using UNO.Shared.Enums;
using UNO.Shared.Models;

namespace UNO.Shared.Logic
{
    public class DeckManager
    {
        public List<Card> CreateDeck()
        {
            List<Card> deck = new List<Card>();
            int id = 1;

            CardColor[] colors =
            {
                CardColor.Red,
                CardColor.Blue,
                CardColor.Green,
                CardColor.Yellow
            };

            foreach (CardColor color in colors)
            {
                deck.Add(new Card { Id = id++, Color = color, Value = CardValue.Zero });

                for (int i = 0; i < 2; i++)
                {
                    deck.Add(new Card { Id = id++, Color = color, Value = CardValue.One });
                    deck.Add(new Card { Id = id++, Color = color, Value = CardValue.Two });
                    deck.Add(new Card { Id = id++, Color = color, Value = CardValue.Three });
                    deck.Add(new Card { Id = id++, Color = color, Value = CardValue.Four });
                    deck.Add(new Card { Id = id++, Color = color, Value = CardValue.Five });
                    deck.Add(new Card { Id = id++, Color = color, Value = CardValue.Six });
                    deck.Add(new Card { Id = id++, Color = color, Value = CardValue.Seven });
                    deck.Add(new Card { Id = id++, Color = color, Value = CardValue.Eight });
                    deck.Add(new Card { Id = id++, Color = color, Value = CardValue.Nine });

                    deck.Add(new Card { Id = id++, Color = color, Value = CardValue.Skip });
                    deck.Add(new Card { Id = id++, Color = color, Value = CardValue.Reverse });
                    deck.Add(new Card { Id = id++, Color = color, Value = CardValue.DrawTwo });
                }
            }

            for (int i = 0; i < 4; i++)
            {
                deck.Add(new Card { Id = id++, Color = CardColor.Wild, Value = CardValue.Wild });
                deck.Add(new Card { Id = id++, Color = CardColor.Wild, Value = CardValue.WildDrawFour });
            }

            return deck;
        }

        public void Shuffle(List<Card> deck)
        {
            Random random = new Random();

            for (int i = deck.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);

                Card temp = deck[i];
                deck[i] = deck[j];
                deck[j] = temp;
            }
        }

        public void DealCards(List<Card> deck, Player player, int cardCount)
        {
            for (int i = 0; i < cardCount; i++)
            {
                player.Hand.Add(deck[0]);
                deck.RemoveAt(0);
            }
        }

        public void DrawCard(List<Card> deck, Player player, int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (deck.Count > 0)
                {
                    player.Hand.Add(deck[0]);
                    deck.RemoveAt(0);
                }
            }
        }
        public void RebuildDeck(List<Card> deck, List<Card> discardPile)
        {
            if (discardPile.Count <= 1)
                return;

            Card topCard = discardPile.Last();

            discardPile.Remove(topCard);

            deck.AddRange(discardPile);

            discardPile.Clear();

            discardPile.Add(topCard);

            Shuffle(deck);
        }
    }
}