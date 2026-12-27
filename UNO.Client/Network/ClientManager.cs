using System.Net.Sockets;
using System.Text;

namespace UNO.Client.Network
{
    public class ClientManager
    {
        private TcpClient? client;
        private NetworkStream? stream;

        public bool Connected =>
            client != null && client.Connected;

        public async Task<bool> Connect()
        {
            try
            {
                client = new TcpClient();

                await client.ConnectAsync("127.0.0.1", 5000);

                stream = client.GetStream();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task Send(string message)
        {
            if (stream == null)
                return;

            byte[] data = Encoding.UTF8.GetBytes(message + "\n");

            await stream.WriteAsync(data, 0, data.Length);
        }

        public NetworkStream? GetStream()
        {
            return stream;
        }
    }
}