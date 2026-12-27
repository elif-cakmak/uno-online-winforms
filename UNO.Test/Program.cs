using UNO.Shared.Enums;
using UNO.Shared.Logic;
using UNO.Shared.Models;

DeckManager deckManager = new DeckManager();

List<Card> deck = new List<Card>();

List<Card> discardPile = new List<Card>();

discardPile.Add(new Card { Id = 1, Color = CardColor.Red, Value = CardValue.Five });
discardPile.Add(new Card { Id = 2, Color = CardColor.Blue, Value = CardValue.Skip });
discardPile.Add(new Card { Id = 3, Color = CardColor.Green, Value = CardValue.Nine });

Console.WriteLine("Deste yeniden oluşturma testi");
Console.WriteLine("-----------------------------");

Console.WriteLine("Başta deste kart sayısı: " + deck.Count);
Console.WriteLine("Başta discard pile kart sayısı: " + discardPile.Count);
Console.WriteLine("Ortadaki son kart: " + discardPile.Last().Color + " " + discardPile.Last().Value);

deckManager.RebuildDeck(deck, discardPile);

Console.WriteLine();
Console.WriteLine("Rebuild sonrası deste kart sayısı: " + deck.Count);
Console.WriteLine("Rebuild sonrası discard pile kart sayısı: " + discardPile.Count);
Console.WriteLine("Ortada kalan kart: " + discardPile.Last().Color + " " + discardPile.Last().Value);

Console.ReadLine();