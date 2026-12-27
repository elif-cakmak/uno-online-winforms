using System.Net.Sockets;
using System.Text;

namespace UNO.Client.Network
{
    public class MessageReceiver
    {
        private readonly StringBuilder buffer = new StringBuilder();

        public async Task Receive(NetworkStream stream, Action<string> onMessage)
        {
            byte[] data = new byte[4096];

            while (true)
            {
                int byteCount = await stream.ReadAsync(data, 0, data.Length);

                if (byteCount == 0)
                    break;

                string incoming = Encoding.UTF8.GetString(data, 0, byteCount);

                buffer.Append(incoming);

                string text = buffer.ToString();

                string[] messages = text.Split('\n');

                buffer.Clear();

                if (!text.EndsWith("\n"))
                    buffer.Append(messages[^1]);

                int count = text.EndsWith("\n") ? messages.Length : messages.Length - 1;

                for (int i = 0; i < count; i++)
                {
                    string message = messages[i].Trim();

                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        onMessage(message);
                    }
                }
            }
        }
    }
}