using System.Net.Sockets;

namespace UNO.Server
{
    public class RoomManager
    {
        private int nextRoomId = 1;

        public List<GameRoom> Rooms { get; set; } = new List<GameRoom>();

        public GameRoom CreateRoom(string roomName, int maxPlayers)
        {
            GameRoom room = new GameRoom
            {
                Id = nextRoomId,
                Name = roomName,
                MaxPlayers = maxPlayers,
                IsGameStarted = false
            };

            nextRoomId++;

            Rooms.Add(room);

            return room;
        }

        public GameRoom? GetRoomById(int roomId)
        {
            return Rooms.FirstOrDefault(r => r.Id == roomId);
        }

        public GameRoom? GetRoomByClient(TcpClient client)
        {
            return Rooms.FirstOrDefault(r => r.Clients.Contains(client));
        }

        public bool JoinRoom(GameRoom room, TcpClient client)
        {
            if (room.IsGameStarted)
                return false;

            if (room.Clients.Count >= room.MaxPlayers)
                return false;

            if (!room.Clients.Contains(client))
                room.Clients.Add(client);

            return true;
        }

        public void LeaveRoom(TcpClient client)
        {
            foreach (GameRoom room in Rooms)
            {
                if (room.Clients.Contains(client))
                {
                    room.Clients.Remove(client);
                    room.ReadyPlayers.Remove(client);

                    if (room.Players.ContainsKey(client))
                        room.Players.Remove(client);
                }
            }

            Rooms.RemoveAll(r => r.Clients.Count == 0);
        }

        public string GetRoomListText()
        {
            List<string> roomTexts = new List<string>();

            foreach (GameRoom room in Rooms)
            {
                string status = room.IsGameStarted ? "Oyunda" : "Bekliyor";

                roomTexts.Add(
                    room.Id + ";" +
                    room.Name + ";" +
                    room.Clients.Count + "/" + room.MaxPlayers + ";" +
                    status
                );
            }

            return string.Join(",", roomTexts);
        }
    }
}