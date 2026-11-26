using System.Net.Sockets;
using System.Text;

namespace ChatClient
{
    /// <summary>
    /// Sunucuya baglanan, mesaj gonderen ve gelen mesajlari olay olarak bildiren sinif.
    /// </summary>
    public class TcpChatClient
    {
        private TcpClient tcpClient;
        private StreamReader reader;
        private StreamWriter writer;

        public bool IsConnected { get; private set; }
        public string Username { get; private set; }

        // sunucudan gelen her satir icin
        public event Action<string> LineReceived;
        // baglanti koptugunda (hata mesaji ile)
        public event Action<string> Disconnected;

        public async Task ConnectAsync(string host, int port, string username)
        {
            tcpClient = new TcpClient();
            await tcpClient.ConnectAsync(host, port);

            NetworkStream stream = tcpClient.GetStream();
            reader = new StreamReader(stream, Encoding.UTF8);
            writer = new StreamWriter(stream, new UTF8Encoding(false));
            writer.AutoFlush = true;

            Username = username;
            IsConnected = true;

            await writer.WriteLineAsync("NAME|" + username);

            _ = ReceiveLoopAsync();
        }

        private async Task ReceiveLoopAsync()
        {
            string reason = "Sunucu baglantiyi kapatti.";
            try
            {
                while (IsConnected)
                {
                    string line = await reader.ReadLineAsync();
                    if (line == null)
                        break;

                    LineReceived?.Invoke(line);
                }
            }
            catch (IOException)
            {
                reason = "Sunucu ile baglanti koptu.";
            }
            catch (ObjectDisposedException)
            {
                reason = "Baglanti kesildi.";
            }

            if (IsConnected)
            {
                IsConnected = false;
                CloseSocket();
                Disconnected?.Invoke(reason);
            }
        }

        public async Task SendMessageAsync(string text)
        {
            await SendRawAsync("MSG|" + text);
        }

        public async Task SendPrivateAsync(string target, string text)
        {
            await SendRawAsync("PM|" + target + "|" + text);
        }

        private async Task SendRawAsync(string line)
        {
            if (!IsConnected)
                throw new InvalidOperationException("Sunucuya bagli degilsiniz.");

            // satir sonu karakteri protokolu bozmasin
            line = line.Replace("\r", " ").Replace("\n", " ");
            await writer.WriteLineAsync(line);
        }

        public void Disconnect()
        {
            if (!IsConnected)
                return;

            IsConnected = false;
            CloseSocket();
        }

        private void CloseSocket()
        {
            try
            {
                tcpClient?.Close();
            }
            catch (Exception)
            {
            }
        }
    }
}
