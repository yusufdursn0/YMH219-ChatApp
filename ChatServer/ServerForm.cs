using System.Net.Sockets;

namespace ChatServer
{
    public partial class ServerForm : Form
    {
        private readonly TcpChatServer server = new TcpChatServer();

        public ServerForm()
        {
            InitializeComponent();
            server.LogMessage += Server_LogMessage;
            server.ClientListChanged += Server_ClientListChanged;
            UpdateStatus();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                server.Start((int)numPort.Value);
                UpdateStatus();
            }
            catch (SocketException ex)
            {
                MessageBox.Show("Sunucu baslatilamadi. Port kullanimda olabilir.\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            server.Stop();
            UpdateStatus();
        }

        private void btnSaveLog_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin dosyasi (*.txt)|*.txt";
                dialog.FileName = "sunucu_log_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".txt";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    File.WriteAllText(dialog.FileName, rtbLog.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Server_LogMessage(string text)
        {
            // olay baska bir thread'den gelirse arayuzu Invoke ile guncelliyoruz
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(Server_LogMessage), text);
                return;
            }
            rtbLog.AppendText(text + Environment.NewLine);
        }

        private void Server_ClientListChanged()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(Server_ClientListChanged));
                return;
            }

            lvClients.Items.Clear();
            foreach (ClientConnection c in server.Clients)
            {
                ListViewItem item = new ListViewItem(c.Username);
                item.SubItems.Add(c.EndPoint);
                item.SubItems.Add(c.ConnectedAt.ToString("HH:mm:ss"));
                lvClients.Items.Add(item);
            }
            lblClientCount.Text = "Bagli istemci: " + server.Clients.Count;
        }

        private void UpdateStatus()
        {
            btnStart.Enabled = !server.IsRunning;
            btnStop.Enabled = server.IsRunning;
            numPort.Enabled = !server.IsRunning;

            if (server.IsRunning)
            {
                lblStatus.Text = "Durum: Calisiyor (port " + numPort.Value + ")";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                lblStatus.Text = "Durum: Durduruldu";
                lblStatus.ForeColor = Color.Firebrick;
            }
        }

        private void ServerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            server.Stop();
        }
    }
}
