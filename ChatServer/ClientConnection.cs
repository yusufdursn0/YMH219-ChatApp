using System.Net.Sockets;
using System.Text;

namespace ChatServer
{
    /// <summary>
    /// Sunucuya bagli olan bir istemcinin bilgilerini ve baglantisini tutar.
    /// </summary>
    public class ClientConnection
    {
        private readonly TcpClient tcpClient;
        private readonly StreamReader reader;
        private readonly StreamWriter writer;

        public string Username { get; set; }
        public string EndPoint { get; private set; }
        public DateTime ConnectedAt { get; private set; }

        public ClientConnection(TcpClient client)
        {
            tcpClient = client;
            NetworkStream stream = client.GetStream();
            reader = new StreamReader(stream, Encoding.UTF8);
            writer = new StreamWriter(stream, new UTF8Encoding(false));
            writer.AutoFlush = true;

            EndPoint = client.Client.RemoteEndPoint.ToString();
            ConnectedAt = DateTime.Now;
            Username = "";
        }

        public Task<string> ReadLineAsync()
        {
            return reader.ReadLineAsync();
        }

        public async Task SendAsync(string line)
        {
            try
            {
                await writer.WriteLineAsync(line);
            }
            catch (Exception)
            {
                // istemci kopmus olabilir, okuma dongusu bunu zaten yakalayacak
            }
        }

        public void Close()
        {
            try
            {
                tcpClient.Close();
            }
            catch (Exception)
            {
            }
        }
    }
}
