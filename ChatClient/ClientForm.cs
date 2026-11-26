using System.Net.Sockets;

namespace ChatClient
{
    public partial class ClientForm : Form
    {
        private const string Everyone = "Herkes";

        private TcpChatClient client;

        public ClientForm()
        {
            InitializeComponent();
            cmbTarget.Items.Add(Everyone);
            cmbTarget.SelectedIndex = 0;
            UpdateConnectionState();
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            if (username == "" || username.Contains('|') || username.Contains(','))
            {
                MessageBox.Show("Gecerli bir kullanici adi girin (| ve , kullanilamaz).", "Uyari",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            client = new TcpChatClient();
            client.LineReceived += Client_LineReceived;
            client.Disconnected += Client_Disconnected;

            btnConnect.Enabled = false;
            lblStatus.Text = "Baglaniyor...";
            lblStatus.ForeColor = Color.DarkOrange;

            try
            {
                await client.ConnectAsync(txtServer.Text.Trim(), (int)numPort.Value, username);
                AddLine("Sunucuya baglanildi.", Color.Gray);
            }
            catch (SocketException ex)
            {
                MessageBox.Show("Sunucuya baglanilamadi. Sunucunun calistigindan ve adresin dogru oldugundan emin olun.\n\n" + ex.Message,
                    "Baglanti Hatasi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            UpdateConnectionState();
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            if (client != null)
            {
                client.Disconnect();
                AddLine("Baglanti kesildi.", Color.Gray);
            }
            ResetUserList();
            UpdateConnectionState();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            await SendCurrentMessage();
        }

        private async void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            // Enter ile de mesaj gonderilebilsin
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await SendCurrentMessage();
            }
        }

        private async Task SendCurrentMessage()
        {
            string text = txtMessage.Text.Trim();
            if (text == "" || client == null || !client.IsConnected)
                return;

            try
            {
                string target = cmbTarget.SelectedItem as string;
                if (target == null || target == Everyone)
                    await client.SendMessageAsync(text);
                else
                    await client.SendPrivateAsync(target, text);

                txtMessage.Clear();
                txtMessage.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mesaj gonderilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Client_LineReceived(string line)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(Client_LineReceived), line);
                return;
            }

            string[] parts = line.Split('|');
            switch (parts[0])
            {
                case "MSG":
                    // MSG|saat|gonderen|metin
                    if (parts.Length >= 4)
                    {
                        string body = string.Join("|", parts.Skip(3));
                        Color color = parts[2] == client.Username ? Color.DarkBlue : Color.Black;
                        AddLine("[" + parts[1] + "] " + parts[2] + ": " + body, color);
                    }
                    break;

                case "PM":
                    if (parts.Length >= 4)
                    {
                        string body = string.Join("|", parts.Skip(3));
                        AddLine("[" + parts[1] + "] (Ozel) " + parts[2] + ": " + body, Color.Purple);
                    }
                    break;

                case "SYS":
                    if (parts.Length >= 3)
                        AddLine("[" + parts[1] + "] * " + parts[2], Color.SeaGreen);
                    break;

                case "USERS":
                    UpdateUserList(parts.Length > 1 ? parts[1] : "");
                    break;

                case "ERR":
                    MessageBox.Show(parts.Length > 1 ? parts[1] : "Sunucu hatasi", "Sunucu Hatasi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
            }
        }

        private void Client_Disconnected(string reason)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(Client_Disconnected), reason);
                return;
            }

            AddLine(reason, Color.Firebrick);
            ResetUserList();
            UpdateConnectionState();
        }

        private void UpdateUserList(string csv)
        {
            string selected = cmbTarget.SelectedItem as string;

            lstUsers.Items.Clear();
            cmbTarget.Items.Clear();
            cmbTarget.Items.Add(Everyone);

            foreach (string name in csv.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                lstUsers.Items.Add(name);
                if (name != client.Username)
                    cmbTarget.Items.Add(name);
            }

            if (selected != null && cmbTarget.Items.Contains(selected))
                cmbTarget.SelectedItem = selected;
            else
                cmbTarget.SelectedIndex = 0;
        }

        private void ResetUserList()
        {
            lstUsers.Items.Clear();
            cmbTarget.Items.Clear();
            cmbTarget.Items.Add(Everyone);
            cmbTarget.SelectedIndex = 0;
        }

        private void AddLine(string text, Color color)
        {
            // AppendText kullaninca renkler kayiyordu, SelectedText ile ekliyoruz
            rtbMessages.SelectionStart = rtbMessages.TextLength;
            rtbMessages.SelectionLength = 0;
            rtbMessages.SelectionColor = color;
            rtbMessages.SelectedText = text + "\n";
            rtbMessages.ScrollToCaret();
        }

        private void UpdateConnectionState()
        {
            bool connected = client != null && client.IsConnected;

            btnConnect.Enabled = !connected;
            btnDisconnect.Enabled = connected;
            btnSend.Enabled = connected;
            txtMessage.Enabled = connected;
            txtServer.Enabled = !connected;
            numPort.Enabled = !connected;
            txtUsername.Enabled = !connected;

            if (connected)
            {
                lblStatus.Text = "Bagli: " + client.Username;
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                lblStatus.Text = "Bagli degil";
                lblStatus.ForeColor = Color.Firebrick;
            }
        }

        private void btnSaveHistory_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin dosyasi (*.txt)|*.txt";
                dialog.FileName = "sohbet_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".txt";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    File.WriteAllText(dialog.FileName, rtbMessages.Text);
                    MessageBox.Show("Mesaj gecmisi kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClientForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            client?.Disconnect();
        }
    }
}
