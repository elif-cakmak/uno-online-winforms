using System.Net.Sockets;
using UNO.Shared.Models;

namespace UNO.Server
{
    public class GameRoom
    {
        public int Id { get; set; }

       

        public string Name { get; set; } = "";

        public int MaxPlayers { get; set; } = 4;

        public bool IsGameStarted { get; set; }

        public List<TcpClient> Clients { get; set; } = new List<TcpClient>();

        public Dictionary<TcpClient, Player> Players { get; set; } = new Dictionary<TcpClient, Player>();

        public HashSet<TcpClient> ReadyPlayers { get; set; } = new HashSet<TcpClient>();
    }
}