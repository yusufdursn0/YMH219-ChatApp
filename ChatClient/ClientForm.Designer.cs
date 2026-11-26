namespace ChatClient
{
    partial class ClientForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            grpConnection = new GroupBox();
            lblStatus = new Label();
            btnDisconnect = new Button();
            btnConnect = new Button();
            txtUsername = new TextBox();
            lblUsername = new Label();
            numPort = new NumericUpDown();
            lblPort = new Label();
            txtServer = new TextBox();
            lblServer = new Label();
            rtbMessages = new RichTextBox();
            lstUsers = new ListBox();
            lblUsers = new Label();
            lblTarget = new Label();
            cmbTarget = new ComboBox();
            txtMessage = new TextBox();
            btnSend = new Button();
            btnSaveHistory = new Button();
            grpConnection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
            SuspendLayout();
            //
            // grpConnection
            //
            grpConnection.Controls.Add(lblStatus);
            grpConnection.Controls.Add(btnDisconnect);
            grpConnection.Controls.Add(btnConnect);
            grpConnection.Controls.Add(txtUsername);
            grpConnection.Controls.Add(lblUsername);
            grpConnection.Controls.Add(numPort);
            grpConnection.Controls.Add(lblPort);
            grpConnection.Controls.Add(txtServer);
            grpConnection.Controls.Add(lblServer);
            grpConnection.Location = new Point(12, 8);
            grpConnection.Name = "grpConnection";
            grpConnection.Size = new Size(745, 85);
            grpConnection.TabIndex = 0;
            grpConnection.TabStop = false;
            grpConnection.Text = "Baglanti";
            //
            // lblServer
            //
            lblServer.AutoSize = true;
            lblServer.Location = new Point(10, 25);
            lblServer.Name = "lblServer";
            lblServer.Text = "Sunucu:";
            //
            // txtServer
            //
            txtServer.Location = new Point(70, 22);
            txtServer.Name = "txtServer";
            txtServer.Size = new Size(120, 23);
            txtServer.TabIndex = 0;
            txtServer.Text = "127.0.0.1";
            //
            // lblPort
            //
            lblPort.AutoSize = true;
            lblPort.Location = new Point(200, 25);
            lblPort.Name = "lblPort";
            lblPort.Text = "Port:";
            //
            // numPort
            //
            numPort.Location = new Point(237, 22);
            numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numPort.Minimum = new decimal(new int[] { 1024, 0, 0, 0 });
            numPort.Name = "numPort";
            numPort.Size = new Size(70, 23);
            numPort.TabIndex = 1;
            numPort.Value = new decimal(new int[] { 5000, 0, 0, 0 });
            //
            // lblUsername
            //
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(320, 25);
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Kullanici adi:";
            //
            // txtUsername
            //
            txtUsername.Location = new Point(400, 22);
            txtUsername.MaxLength = 20;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(120, 23);
            txtUsername.TabIndex = 2;
            //
            // btnConnect
            //
            btnConnect.Location = new Point(530, 20);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(85, 28);
            btnConnect.TabIndex = 3;
            btnConnect.Text = "Baglan";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            //
            // btnDisconnect
            //
            btnDisconnect.Location = new Point(620, 20);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(110, 28);
            btnDisconnect.TabIndex = 4;
            btnDisconnect.Text = "Baglantiyi Kes";
            btnDisconnect.UseVisualStyleBackColor = true;
            btnDisconnect.Click += btnDisconnect_Click;
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatus.Location = new Point(10, 57);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Bagli degil";
            //
            // rtbMessages
            //
            rtbMessages.BackColor = Color.White;
            rtbMessages.Font = new Font("Segoe UI", 10F);
            rtbMessages.Location = new Point(12, 100);
            rtbMessages.Name = "rtbMessages";
            rtbMessages.ReadOnly = true;
            rtbMessages.Size = new Size(560, 300);
            rtbMessages.TabIndex = 1;
            rtbMessages.Text = "";
            //
            // lblUsers
            //
            lblUsers.AutoSize = true;
            lblUsers.Location = new Point(582, 100);
            lblUsers.Name = "lblUsers";
            lblUsers.Text = "Cevrimici kullanicilar:";
            //
            // lstUsers
            //
            lstUsers.Location = new Point(582, 120);
            lstUsers.Name = "lstUsers";
            lstUsers.Size = new Size(150, 244);
            lstUsers.TabIndex = 2;
            //
            // btnSaveHistory
            //
            btnSaveHistory.Location = new Point(582, 370);
            btnSaveHistory.Name = "btnSaveHistory";
            btnSaveHistory.Size = new Size(150, 30);
            btnSaveHistory.TabIndex = 3;
            btnSaveHistory.Text = "Gecmisi Kaydet";
            btnSaveHistory.UseVisualStyleBackColor = true;
            btnSaveHistory.Click += btnSaveHistory_Click;
            //
            // lblTarget
            //
            lblTarget.AutoSize = true;
            lblTarget.Location = new Point(12, 417);
            lblTarget.Name = "lblTarget";
            lblTarget.Text = "Alici:";
            //
            // cmbTarget
            //
            cmbTarget.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTarget.Location = new Point(50, 413);
            cmbTarget.Name = "cmbTarget";
            cmbTarget.Size = new Size(110, 23);
            cmbTarget.TabIndex = 4;
            //
            // txtMessage
            //
            txtMessage.Location = new Point(168, 413);
            txtMessage.Name = "txtMessage";
            txtMessage.PlaceholderText = "Mesajinizi yazin ve Enter'a basin...";
            txtMessage.Size = new Size(404, 23);
            txtMessage.TabIndex = 5;
            txtMessage.KeyDown += txtMessage_KeyDown;
            //
            // btnSend
            //
            btnSend.Location = new Point(582, 410);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(150, 28);
            btnSend.TabIndex = 6;
            btnSend.Text = "Mesaj Gonder";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            //
            // ClientForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(770, 450);
            Controls.Add(btnSend);
            Controls.Add(txtMessage);
            Controls.Add(cmbTarget);
            Controls.Add(lblTarget);
            Controls.Add(btnSaveHistory);
            Controls.Add(lstUsers);
            Controls.Add(lblUsers);
            Controls.Add(rtbMessages);
            Controls.Add(grpConnection);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ClientForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 Chat - Istemci";
            FormClosing += ClientForm_FormClosing;
            grpConnection.ResumeLayout(false);
            grpConnection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpConnection;
        private Label lblStatus;
        private Button btnDisconnect;
        private Button btnConnect;
        private TextBox txtUsername;
        private Label lblUsername;
        private NumericUpDown numPort;
        private Label lblPort;
        private TextBox txtServer;
        private Label lblServer;
        private RichTextBox rtbMessages;
        private ListBox lstUsers;
        private Label lblUsers;
        private Label lblTarget;
        private ComboBox cmbTarget;
        private TextBox txtMessage;
        private Button btnSend;
        private Button btnSaveHistory;
    }
}
