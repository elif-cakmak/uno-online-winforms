using System.Net;
using System.Net.Sockets;
using System.Text;
using UNO.Shared.Enums;
using UNO.Shared.Logic;
using UNO.Shared.Models;
using UNO.Server;

List<TcpClient> clients = new();
Dictionary<TcpClient, string> playerNames = new();

RoomManager roomManager = new RoomManager();

DeckManager deckManager = new DeckManager();
RuleEngine ruleEngine = new RuleEngine();

Dictionary<GameRoom, List<Card>> roomDecks = new();
Dictionary<GameRoom, List<Card>> roomDiscardPiles = new();
Dictionary<GameRoom, Card?> roomTopCards = new();
Dictionary<GameRoom, CardColor> roomCurrentColors = new();
Dictionary<GameRoom, List<TcpClient>> roomTurnOrders = new();
Dictionary<GameRoom, int> roomCurrentPlayerIndexes = new();
Dictionary<GameRoom, int> roomDirections = new();
Dictionary<GameRoom, int> roomTurnTokens = new();
Dictionary<GameRoom, TcpClient> roomOwners = new();

int playerCounter = 1;

TcpListener server = new TcpListener(IPAddress.Any, 5000);
server.Start();

Console.WriteLine("UNO Server başlatıldı.");
Console.WriteLine("Port: 5000");
Console.WriteLine("Oyuncular bekleniyor...");

while (true)
{
    TcpClient client = await server.AcceptTcpClientAsync();
    clients.Add(client);

    Console.WriteLine("Yeni bağlantı geldi. Toplam: " + clients.Count);

    _ = Task.Run(() => HandleClient(client));
}

async Task HandleClient(TcpClient client)
{
    NetworkStream stream = client.GetStream();
    byte[] buffer = new byte[4096];
    StringBuilder messageBuffer = new StringBuilder();

    try
    {
        while (true)
        {
            int byteCount = await stream.ReadAsync(buffer, 0, buffer.Length);

            if (byteCount == 0)
                break;

            string incoming = Encoding.UTF8.GetString(buffer, 0, byteCount);
            messageBuffer.Append(incoming);

            string allText = messageBuffer.ToString();
            string[] messages = allText.Split('\n');

            messageBuffer.Clear();

            if (!allText.EndsWith("\n"))
                messageBuffer.Append(messages[^1]);

            int count = allText.EndsWith("\n") ? messages.Length : messages.Length - 1;

            for (int i = 0; i < count; i++)
            {
                string message = messages[i].Trim();

                if (!string.IsNullOrWhiteSpace(message))
                {
                    Console.WriteLine("Gelen mesaj: " + message);
                    await ProcessMessage(client, message);
                }
            }
        }
    }
    catch
    {
        Console.WriteLine("Bağlantı koptu.");
    }

    await RemoveClient(client);
}

async Task ProcessMessage(TcpClient client, string message)
{
    string[] parts = message.Split('|');
    string command = parts[0];

    if (command == "JOIN")
        await JoinServer(client, parts);

    else if (command == "LIST_ROOMS")
        await SendRoomList(client);

    else if (command == "CREATE_ROOM")
        await CreateRoom(client, parts);

    else if (command == "JOIN_ROOM")
        await JoinRoom(client, parts);

    else if (command == "ROOM_CHAT")
        await RoomChat(client, parts);

    else if (command == "ROOM_READY")
        await RoomReady(client);

    else if (command == "ROOM_START")
        await RoomStart(client);

    else if (command == "PLAY")
        await PlayCardCommand(client, parts);

    else if (command == "DRAW")
        await DrawCardCommand(client);

    else if (command == "UNO")
        await SayUnoCommand(client);

    else if (command == "RESTART")
        await RestartRoom(client);

    else if (command == "LEAVE_ROOM")
        await LeaveRoom(client);

    else if (command == "CHAT")
        await GameChat(client, parts);
}

async Task JoinServer(TcpClient client, string[] parts)
{
    string username;

    if (parts.Length > 1 && parts[1] != "AUTO" && !string.IsNullOrWhiteSpace(parts[1]))
    {
        username = parts[1];
    }
    else
    {
        username = "Oyuncu" + playerCounter;
        playerCounter++;
    }

    playerNames[client] = username;

    await SendMessage(client, "SERVER|Hoş geldin " + username);
    await SendRoomList(client);
}

async Task SendRoomList(TcpClient client)
{
    string roomText = roomManager.GetRoomListText();
    await SendMessage(client, "ROOM_LIST|" + roomText);
}

async Task BroadcastRoomList()
{
    string roomText = roomManager.GetRoomListText();

    foreach (TcpClient client in clients.ToList())
    {
        await SendMessage(client, "ROOM_LIST|" + roomText);
    }
}

async Task CreateRoom(TcpClient client, string[] parts)
{
    string roomName = parts.Length > 1 ? parts[1] : "Yeni Oda";

    int maxPlayers = 4;

    if (parts.Length > 2)
        int.TryParse(parts[2], out maxPlayers);

    if (maxPlayers < 2)
        maxPlayers = 2;

    if (maxPlayers > 4)
        maxPlayers = 4;

    GameRoom room = roomManager.CreateRoom(roomName, maxPlayers);
    roomOwners[room] = client;

    await SendMessage(client, "SERVER|Oda oluşturuldu: " + room.Name);

    await BroadcastRoomList();

    await JoinRoom(client, new string[] { "JOIN_ROOM", room.Id.ToString() });
}

async Task JoinRoom(TcpClient client, string[] parts)
{
    if (parts.Length < 2)
        return;

    int roomId = int.Parse(parts[1]);

    GameRoom? room = roomManager.GetRoomById(roomId);

    if (room == null)
    {
        await SendMessage(client, "ERROR|Oda bulunamadı.");
        return;
    }

    bool joined = roomManager.JoinRoom(room, client);

    if (!joined)
    {
        await SendMessage(client, "ERROR|Odaya girilemedi. Oda dolu veya oyun başladı.");
        return;
    }

    string username = playerNames.ContainsKey(client) ? playerNames[client] : "Oyuncu";

    room.Players[client] = new Player
    {
        Id = playerCounter++,
        Username = username
    };

    string ownerText = roomOwners.ContainsKey(room) && roomOwners[room] == client
    ? "OWNER"
    : "PLAYER";

    await SendMessage(client, "ROOM_JOINED|" + room.Id + "|" + room.Name + "|" + room.MaxPlayers + "|" + ownerText);

    await BroadcastToRoom(room, "ROOM_CHAT|Sistem|" + username + " odaya katıldı.");

    await BroadcastRoomPlayers(room);

    await BroadcastRoomList();
}

async Task RoomChat(TcpClient client, string[] parts)
{
    GameRoom? room = roomManager.GetRoomByClient(client);

    if (room == null)
        return;

    string message = parts.Length > 1 ? parts[1] : "";
    string username = playerNames.ContainsKey(client) ? playerNames[client] : "Oyuncu";

    await BroadcastToRoom(room, "ROOM_CHAT|" + username + "|" + message);
}

async Task RoomReady(TcpClient client)
{
    GameRoom? room = roomManager.GetRoomByClient(client);

    if (room == null)
        return;

    if (room.IsGameStarted)
    {
        await SendMessage(client, "ERROR|Oyun zaten başladı.");
        return;
    }

    room.ReadyPlayers.Add(client);

    string username = playerNames[client];

    await BroadcastToRoom(room, "ROOM_CHAT|Sistem|" + username + " hazır oldu.");
    await BroadcastRoomPlayers(room);
    await BroadcastRoomList();
}

async Task RoomStart(TcpClient client)
{
    GameRoom? room = roomManager.GetRoomByClient(client);

    if (room == null)
    {
        await SendMessage(client, "ERROR|Oda bulunamadı.");
        return;
    }

    if (!roomOwners.ContainsKey(room) || roomOwners[room] != client)
    {
        await SendMessage(client, "ERROR|Oyunu sadece oda sahibi başlatabilir.");
        return;
    }

    if (room.IsGameStarted)
    {
        await SendMessage(client, "ERROR|Oyun zaten başladı.");
        return;
    }

    if (room.Clients.Count < 2)
    {
        await SendMessage(client, "ERROR|Oyunu başlatmak için en az 2 oyuncu gerekli.");
        return;
    }

    if (room.ReadyPlayers.Count != room.Clients.Count)
    {
        await SendMessage(client, "ERROR|Oyunu başlatmak için odadaki herkes hazır olmalı.");
        return;
    }

    await StartGame(room);
}

async Task StartGame(GameRoom room)
{
    room.IsGameStarted = true;

    if (!roomTurnTokens.ContainsKey(room))
        roomTurnTokens[room] = 0;

    roomTurnTokens[room]++;

    await BroadcastToRoom(room, "GAME|Oyun başladı.");

    List<Card> deck = deckManager.CreateDeck();
    deckManager.Shuffle(deck);

    List<Card> discardPile = new();

    roomDecks[room] = deck;
    roomDiscardPiles[room] = discardPile;
    roomTurnOrders[room] = room.Clients.ToList();
    roomCurrentPlayerIndexes[room] = 0;
    roomDirections[room] = 1;

    foreach (TcpClient playerClient in room.Clients)
    {
        Player player = room.Players[playerClient];

        player.Hand.Clear();
        player.SaidUno = false;
        player.Score = 0;

        deckManager.DealCards(deck, player, 7);

        await SendHand(room, playerClient);
    }

    Card topCard = deck[0];
    deck.RemoveAt(0);

    discardPile.Add(topCard);

    roomTopCards[room] = topCard;
    roomCurrentColors[room] = topCard.Color == CardColor.Wild ? CardColor.Red : topCard.Color;

    await BroadcastToRoom(room, "TOPCARD|" + CardToText(topCard));
    await BroadcastToRoom(room, "CURRENTCOLOR|" + roomCurrentColors[room]);
    await BroadcastToRoom(room, "DECKCOUNT|" + deck.Count);

    await SendTurnInfo(room);

    await BroadcastRoomList();
}

async Task PlayCardCommand(TcpClient client, string[] parts)
{
    GameRoom? room = roomManager.GetRoomByClient(client);

    if (room == null || !room.IsGameStarted)
        return;

    if (!IsPlayersTurn(room, client))
    {
        await SendMessage(client, "ERROR|Sıra sende değil.");
        return;
    }

    if (parts.Length < 2)
    {
        await SendMessage(client, "ERROR|Kart bilgisi eksik.");
        return;
    }

    Player player = room.Players[client];

    Card? selectedCard = FindCardInHand(player, parts[1]);

    if (selectedCard == null)
    {
        await SendMessage(client, "ERROR|Bu kart elinde yok.");
        return;
    }

    Card topCard = roomTopCards[room]!;
    CardColor currentColor = roomCurrentColors[room];

    CardColor chosenColor = currentColor;

    if (parts.Length >= 3)
        Enum.TryParse(parts[2], out chosenColor);

    bool valid = ruleEngine.IsValidMove(selectedCard, topCard, currentColor);

    if (!valid)
    {
        await SendMessage(client, "ERROR|Geçersiz hamle.");
        return;
    }

    ruleEngine.PlayCard(player, selectedCard);

    roomTopCards[room] = selectedCard;
    roomDiscardPiles[room].Add(selectedCard);

    if (selectedCard.Value == CardValue.Wild || selectedCard.Value == CardValue.WildDrawFour)
        roomCurrentColors[room] = chosenColor;
    else
        roomCurrentColors[room] = selectedCard.Color;

    await BroadcastToRoom(room, "PLAYED|" + player.Username + "|" + CardToText(selectedCard));
    await BroadcastToRoom(room, "TOPCARD|" + CardToText(selectedCard));
    await BroadcastToRoom(room, "CURRENTCOLOR|" + roomCurrentColors[room]);

    await SendHand(room, client);

    if (player.Hand.Count == 1)
    {
        player.SaidUno = false;

        await SendMessage(client, "UNO_WARNING|UNO demeyi unutma!");

        await BroadcastToOthers(
            room,
            client,
            "UNO_INFO|" + player.Username + " oyuncusunun elinde 1 kart kaldı."
        );

        _ = Task.Run(async () =>
        {
            await Task.Delay(5000);

            if (!room.IsGameStarted)
                return;

            if (!room.Players.ContainsKey(client))
                return;

            Player checkPlayer = room.Players[client];

            if (checkPlayer.Hand.Count == 1 && !checkPlayer.SaidUno)
            {
                DrawCardsSafely(room, checkPlayer, 2);

                await SendHand(room, client);

                await SendMessage(
                    client,
                    "UNO_PENALTY|UNO demediğin için 2 kart ceza çektin!"
                );

                await BroadcastToOthers(
                    room,
                    client,
                    "UNO_INFO|" + checkPlayer.Username + " UNO demediği için 2 kart ceza çekti."
                );

                await BroadcastToRoom(room, "DECKCOUNT|" + roomDecks[room].Count);
            }
        });
    }

    if (player.Hand.Count == 0)
    {
        await EndGame(room, player);
        return;
    }

    await ApplyCardEffect(room, selectedCard);

    await BroadcastToRoom(room, "DECKCOUNT|" + roomDecks[room].Count);

    await SendTurnInfo(room);
}

async Task ApplyCardEffect(GameRoom room, Card card)
{
    if (card.Value == CardValue.Skip)
    {
        MoveNextTurn(room);
        MoveNextTurn(room);
    }
    else if (card.Value == CardValue.Reverse)
    {
        roomDirections[room] *= -1;

        if (roomTurnOrders[room].Count == 2)
        {
            MoveNextTurn(room);
            MoveNextTurn(room);
        }
        else
        {
            MoveNextTurn(room);
        }
    }
    else if (card.Value == CardValue.DrawTwo)
    {
        MoveNextTurn(room);

        TcpClient targetClient = GetCurrentClient(room);
        Player targetPlayer = room.Players[targetClient];

        DrawCardsSafely(room, targetPlayer, 2);

        await SendHand(room, targetClient);
        await BroadcastToRoom(room, "EFFECT|" + targetPlayer.Username + " 2 kart çekti.");

        MoveNextTurn(room);
    }
    else if (card.Value == CardValue.WildDrawFour)
    {
        MoveNextTurn(room);

        TcpClient targetClient = GetCurrentClient(room);
        Player targetPlayer = room.Players[targetClient];

        DrawCardsSafely(room, targetPlayer, 4);

        await SendHand(room, targetClient);
        await BroadcastToRoom(room, "EFFECT|" + targetPlayer.Username + " 4 kart çekti.");

        MoveNextTurn(room);
    }
    else
    {
        MoveNextTurn(room);
    }
}

async Task DrawCardCommand(TcpClient client)
{
    GameRoom? room = roomManager.GetRoomByClient(client);

    if (room == null || !room.IsGameStarted)
        return;

    if (!IsPlayersTurn(room, client))
    {
        await SendMessage(client, "ERROR|Sıra sende değil.");
        return;
    }

    Player player = room.Players[client];

    DrawCardsSafely(room, player, 1);

    await SendHand(room, client);
    await BroadcastToRoom(room, "DRAW|" + player.Username + " kart çekti.");
    await BroadcastToRoom(room, "DECKCOUNT|" + roomDecks[room].Count);

    MoveNextTurn(room);

    await SendTurnInfo(room);
}

async Task SayUnoCommand(TcpClient client)
{
    GameRoom? room = roomManager.GetRoomByClient(client);

    if (room == null)
        return;

    Player player = room.Players[client];

    if (player.Hand.Count == 1)
    {
        player.SaidUno = true;
        await BroadcastToRoom(room, "UNO|" + player.Username + " UNO dedi!");
    }
    else
    {
        await SendMessage(client, "ERROR|UNO demek için elinde 1 kart olmalı.");
    }
}

async Task EndGame(GameRoom room, Player winner)
{
    room.IsGameStarted = false;

    if (!roomTurnTokens.ContainsKey(room))
        roomTurnTokens[room] = 0;

    roomTurnTokens[room]++;

    foreach (Player player in room.Players.Values)
    {
        player.Score = CalculateHandScore(player);
    }

    winner.Score = 0;

    await BroadcastToRoom(room, "GAMEOVER|Kazanan: " + winner.Username);

    List<Player> otherPlayers = room.Players.Values
        .Where(p => p != winner)
        .OrderBy(p => p.Score)
        .ToList();

    int place = 1;

    await BroadcastToRoom(room, "RANK|" + place + "|" + winner.Username + "|0");

    place++;

    foreach (Player player in otherPlayers)
    {
        await BroadcastToRoom(room, "RANK|" + place + "|" + player.Username + "|" + player.Score);
        place++;
    }

    room.ReadyPlayers.Clear();

    foreach (Player player in room.Players.Values)
    {
        player.Hand.Clear();
        player.SaidUno = false;
    }

    foreach (TcpClient playerClient in room.Clients.ToList())
    {
        await SendHand(room, playerClient);
    }

    await BroadcastToRoom(room, "SERVER|Oyun bitti. Tekrar oynamak için yeniden hazır olun.");
    await BroadcastToRoom(room, "TOPCARD|-");
    await BroadcastToRoom(room, "CURRENTCOLOR|-");

    await BroadcastRoomPlayers(room);
    await BroadcastRoomList();
}

async Task RestartRoom(TcpClient client)
{
    GameRoom? room = roomManager.GetRoomByClient(client);

    if (room == null)
        return;

    room.IsGameStarted = false;
    room.ReadyPlayers.Clear();

    if (!roomTurnTokens.ContainsKey(room))
        roomTurnTokens[room] = 0;

    roomTurnTokens[room]++;

    if (roomDecks.ContainsKey(room))
        roomDecks[room].Clear();

    if (roomDiscardPiles.ContainsKey(room))
        roomDiscardPiles[room].Clear();

    foreach (Player player in room.Players.Values)
    {
        player.Hand.Clear();
        player.Score = 0;
        player.SaidUno = false;
    }

    foreach (TcpClient playerClient in room.Clients.ToList())
    {
        await SendHand(room, playerClient);
    }

    await BroadcastToRoom(room, "RESET|Oyun sıfırlandı. Yeniden hazır olun.");
    await BroadcastToRoom(room, "TOPCARD|-");
    await BroadcastToRoom(room, "CURRENTCOLOR|-");

    await BroadcastRoomPlayers(room);
    await BroadcastRoomList();
}

void DrawCardsSafely(GameRoom room, Player player, int count)
{
    List<Card> deck = roomDecks[room];
    List<Card> discardPile = roomDiscardPiles[room];

    for (int i = 0; i < count; i++)
    {
        if (deck.Count == 0)
            deckManager.RebuildDeck(deck, discardPile);

        if (deck.Count > 0)
        {
            player.Hand.Add(deck[0]);
            deck.RemoveAt(0);
        }
    }
}

bool IsPlayersTurn(GameRoom room, TcpClient client)
{
    if (!roomTurnOrders.ContainsKey(room))
        return false;

    List<TcpClient> turnOrder = roomTurnOrders[room];

    if (turnOrder.Count == 0)
        return false;

    return turnOrder[roomCurrentPlayerIndexes[room]] == client;
}

TcpClient GetCurrentClient(GameRoom room)
{
    return roomTurnOrders[room][roomCurrentPlayerIndexes[room]];
}

void MoveNextTurn(GameRoom room)
{
    int playerCount = roomTurnOrders[room].Count;

    if (playerCount == 0)
        return;

    roomCurrentPlayerIndexes[room] =
        (roomCurrentPlayerIndexes[room] + roomDirections[room]) % playerCount;

    if (roomCurrentPlayerIndexes[room] < 0)
        roomCurrentPlayerIndexes[room] += playerCount;
}

async Task SendTurnInfo(GameRoom room)
{
    if (!room.IsGameStarted)
        return;

    TcpClient currentClient = GetCurrentClient(room);

    string username = playerNames[currentClient];

    await BroadcastToRoom(room, "TURN|" + username);

    StartTurnTimeout(room, currentClient);
}

void StartTurnTimeout(GameRoom room, TcpClient turnClient)
{
    if (!roomTurnTokens.ContainsKey(room))
        roomTurnTokens[room] = 0;

    roomTurnTokens[room]++;

    int token = roomTurnTokens[room];

    _ = Task.Run(async () =>
    {
        await Task.Delay(30000);

        if (!room.IsGameStarted)
            return;

        if (!roomTurnTokens.ContainsKey(room))
            return;

        if (roomTurnTokens[room] != token)
            return;

        if (!room.Clients.Contains(turnClient))
            return;

        if (!IsPlayersTurn(room, turnClient))
            return;

        Player player = room.Players[turnClient];

        DrawCardsSafely(room, player, 1);

        await SendHand(room, turnClient);

        await BroadcastToRoom(
            room,
            "TIMEOUT|" + player.Username + " süre dolduğu için 1 kart çekti."
        );

        await BroadcastToRoom(room, "DECKCOUNT|" + roomDecks[room].Count);

        MoveNextTurn(room);

        await SendTurnInfo(room);
    });
}

async Task SendHand(GameRoom room, TcpClient client)
{
    if (!room.Players.ContainsKey(client))
        return;

    Player player = room.Players[client];

    string handText = ConvertHandToText(player.Hand);

    await SendMessage(client, "HAND|" + handText);
}

Card? FindCardInHand(Player player, string cardText)
{
    foreach (Card card in player.Hand)
    {
        if (CardToText(card) == cardText)
            return card;
    }

    return null;
}

string ConvertHandToText(List<Card> hand)
{
    List<string> cardTexts = new();

    foreach (Card card in hand)
        cardTexts.Add(CardToText(card));

    return string.Join(",", cardTexts);
}

string CardToText(Card card)
{
    return card.Color + "-" + card.Value;
}

int CalculateHandScore(Player player)
{
    int total = 0;

    foreach (Card card in player.Hand)
    {
        total += GetCardScore(card);
    }

    return total;
}

int GetCardScore(Card card)
{
    if (card.Value == CardValue.Zero)
        return 0;

    if (card.Value == CardValue.One)
        return 1;

    if (card.Value == CardValue.Two)
        return 2;

    if (card.Value == CardValue.Three)
        return 3;

    if (card.Value == CardValue.Four)
        return 4;

    if (card.Value == CardValue.Five)
        return 5;

    if (card.Value == CardValue.Six)
        return 6;

    if (card.Value == CardValue.Seven)
        return 7;

    if (card.Value == CardValue.Eight)
        return 8;

    if (card.Value == CardValue.Nine)
        return 9;

    if (card.Value == CardValue.Skip ||
        card.Value == CardValue.Reverse ||
        card.Value == CardValue.DrawTwo)
        return 20;

    if (card.Value == CardValue.Wild ||
        card.Value == CardValue.WildDrawFour)
        return 50;

    return 0;
}

async Task BroadcastRoomPlayers(GameRoom room)
{
    List<string> names = new();

    foreach (TcpClient client in room.Clients)
    {
        if (playerNames.ContainsKey(client))
        {
            string name = playerNames[client];

            if (room.ReadyPlayers.Contains(client))
                name += " (Hazır)";
            else
                name += " (Bekliyor)";

            names.Add(name);
        }
    }

    while (names.Count < room.MaxPlayers)
    {
        names.Add("Boş Slot");
    }

    await BroadcastToRoom(room, "ROOM_PLAYERS|" + string.Join(",", names));
}

async Task BroadcastToRoom(GameRoom room, string message)
{
    foreach (TcpClient client in room.Clients.ToList())
    {
        await SendMessage(client, message);
    }
}

async Task BroadcastToOthers(GameRoom room, TcpClient excludedClient, string message)
{
    foreach (TcpClient client in room.Clients.ToList())
    {
        if (client != excludedClient)
        {
            await SendMessage(client, message);
        }
    }
}

async Task RemoveClient(TcpClient client)
{
    clients.Remove(client);

    GameRoom? room = roomManager.GetRoomByClient(client);

    roomManager.LeaveRoom(client);

    if (playerNames.ContainsKey(client))
    {
        Console.WriteLine(playerNames[client] + " ayrıldı.");
        playerNames.Remove(client);
    }

    client.Close();

    if (room != null)
    {
        await BroadcastRoomPlayers(room);
    }

    await BroadcastRoomList();
}

async Task LeaveRoom(TcpClient client)
{
    GameRoom? room = roomManager.GetRoomByClient(client);

    if (room == null)
        return;

    string username = playerNames.ContainsKey(client) ? playerNames[client] : "Oyuncu";

    roomManager.LeaveRoom(client);
    if (roomOwners.ContainsKey(room) && roomOwners[room] == client)
    {
        if (room.Clients.Count > 0)
            roomOwners[room] = room.Clients[0];
        else
            roomOwners.Remove(room);
    }

    await BroadcastToRoom(room, "ROOM_CHAT|Sistem|" + username + " odadan ayrıldı.");
    await BroadcastRoomPlayers(room);
    await BroadcastRoomList();

    await SendMessage(client, "LEFT_ROOM");
}

async Task SendMessage(TcpClient client, string message)
{
    try
    {
        byte[] data = Encoding.UTF8.GetBytes(message + "\n");

        NetworkStream stream = client.GetStream();

        await stream.WriteAsync(data, 0, data.Length);
    }
    catch
    {
        Console.WriteLine("Mesaj gönderilemedi.");
    }

    
}

async Task GameChat(TcpClient client, string[] parts)
{
    GameRoom? room = roomManager.GetRoomByClient(client);

    if (room == null)
        return;

    string username = playerNames.ContainsKey(client) ? playerNames[client] : "Oyuncu";
    string text = parts.Length > 1 ? parts[1] : "";

    if (string.IsNullOrWhiteSpace(text))
        return;

    await BroadcastToRoom(room, "CHAT|" + username + ": " + text);
}