using System.Net;
using System.Net.Sockets;

namespace ChatServer
{
    /// <summary>
    /// TcpListener ile istemcileri kabul eden ve mesajlari herkese dagitan sunucu.
    ///
    /// Protokol (her mesaj tek satir, alanlar | ile ayrilir):
    ///   istemci -> sunucu : NAME|kullanici   MSG|metin   PM|alici|metin
    ///   sunucu -> istemci : MSG|saat|gonderen|metin   PM|saat|gonderen|metin
    ///                       SYS|saat|metin   USERS|ad1,ad2   ERR|metin
    /// </summary>
    public class TcpChatServer
    {
        private TcpListener listener;
        private readonly List<ClientConnection> clients = new List<ClientConnection>();

        public bool IsRunning { get; private set; }

        // Form bu olaylara abone olup ekrani gunceller
        public event Action<string> LogMessage;
        public event Action ClientListChanged;

        public List<ClientConnection> Clients
        {
            get { return clients.ToList(); }
        }

        public void Start(int port)
        {
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            IsRunning = true;
            Log("Sunucu " + port + " portunda baslatildi.");

            _ = AcceptLoopAsync();
        }

        public void Stop()
        {
            if (!IsRunning)
                return;

            IsRunning = false;
            listener.Stop();

            foreach (ClientConnection c in clients.ToList())
                c.Close();
            clients.Clear();

            ClientListChanged?.Invoke();
            Log("Sunucu durduruldu.");
        }

        private async Task AcceptLoopAsync()
        {
            while (IsRunning)
            {
                try
                {
                    TcpClient tcpClient = await listener.AcceptTcpClientAsync();
                    ClientConnection client = new ClientConnection(tcpClient);
                    _ = HandleClientAsync(client);
                }
                catch (ObjectDisposedException)
                {
                    break;   // Stop() cagrilinca buraya duser
                }
                catch (SocketException)
                {
                    break;
                }
            }
        }

        private async Task HandleClientAsync(ClientConnection client)
        {
            try
            {
                // ilk satir kullanici adi olmali
                string first = await client.ReadLineAsync();
                if (first == null || !first.StartsWith("NAME|"))
                {
                    client.Close();
                    return;
                }

                string name = first.Substring(5).Trim();
                if (name == "" || clients.Any(c => c.Username.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    await client.SendAsync("ERR|Bu kullanici adi kullaniliyor veya bos.");
                    client.Close();
                    return;
                }

                client.Username = name;
                clients.Add(client);
                ClientListChanged?.Invoke();
                Log(name + " baglandi (" + client.EndPoint + ")");

                await BroadcastAsync("SYS|" + Now() + "|" + name + " sohbete katildi.");
                await SendUserListAsync();

                while (IsRunning)
                {
                    string line = await client.ReadLineAsync();
                    if (line == null)
                        break;   // istemci baglantiyi kapatti

                    await ProcessLineAsync(client, line);
                }
            }
            catch (IOException)
            {
                // baglanti aniden koptu
            }
            catch (ObjectDisposedException)
            {
            }

            await RemoveClientAsync(client);
        }

        private async Task ProcessLineAsync(ClientConnection sender, string line)
        {
            if (line.StartsWith("MSG|"))
            {
                string text = line.Substring(4);
                Log(sender.Username + ": " + text);
                await BroadcastAsync("MSG|" + Now() + "|" + sender.Username + "|" + text);
            }
            else if (line.StartsWith("PM|"))
            {
                // PM|alici|metin
                string[] parts = line.Split('|', 3);
                if (parts.Length < 3)
                    return;

                ClientConnection target = clients.FirstOrDefault(c => c.Username == parts[1]);
                if (target == null)
                {
                    await sender.SendAsync("SYS|" + Now() + "|" + parts[1] + " bulunamadi.");
                    return;
                }

                string msg = "PM|" + Now() + "|" + sender.Username + "|" + parts[2];
                await target.SendAsync(msg);
                await sender.SendAsync("PM|" + Now() + "|" + sender.Username + " -> " + target.Username + "|" + parts[2]);
                Log("(ozel) " + sender.Username + " -> " + target.Username + ": " + parts[2]);
            }
        }

        private async Task RemoveClientAsync(ClientConnection client)
        {
            client.Close();
            if (!clients.Remove(client))
                return;

            ClientListChanged?.Invoke();
            Log(client.Username + " ayrildi.");

            if (IsRunning)
            {
                await BroadcastAsync("SYS|" + Now() + "|" + client.Username + " sohbetten ayrildi.");
                await SendUserListAsync();
            }
        }

        private async Task BroadcastAsync(string line)
        {
            foreach (ClientConnection c in clients.ToList())
                await c.SendAsync(line);
        }

        private Task SendUserListAsync()
        {
            string names = string.Join(",", clients.Select(c => c.Username));
            return BroadcastAsync("USERS|" + names);
        }

        private void Log(string text)
        {
            LogMessage?.Invoke("[" + Now() + "] " + text);
        }

        private static string Now()
        {
            return DateTime.Now.ToString("HH:mm:ss");
        }
    }
}
