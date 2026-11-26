namespace ChatServer
{
    partial class ServerForm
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
            lblPort = new Label();
            numPort = new NumericUpDown();
            btnStart = new Button();
            btnStop = new Button();
            lblStatus = new Label();
            grpClients = new GroupBox();
            lvClients = new ListView();
            colUser = new ColumnHeader();
            colEndPoint = new ColumnHeader();
            colTime = new ColumnHeader();
            lblClientCount = new Label();
            grpLog = new GroupBox();
            rtbLog = new RichTextBox();
            btnSaveLog = new Button();
            ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
            grpClients.SuspendLayout();
            grpLog.SuspendLayout();
            SuspendLayout();
            //
            // lblPort
            //
            lblPort.AutoSize = true;
            lblPort.Location = new Point(12, 19);
            lblPort.Name = "lblPort";
            lblPort.Text = "Port:";
            //
            // numPort
            //
            numPort.Location = new Point(50, 15);
            numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numPort.Minimum = new decimal(new int[] { 1024, 0, 0, 0 });
            numPort.Name = "numPort";
            numPort.Size = new Size(80, 23);
            numPort.TabIndex = 0;
            numPort.Value = new decimal(new int[] { 5000, 0, 0, 0 });
            //
            // btnStart
            //
            btnStart.Location = new Point(145, 12);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(120, 30);
            btnStart.TabIndex = 1;
            btnStart.Text = "Sunucuyu Baslat";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            //
            // btnStop
            //
            btnStop.Location = new Point(271, 12);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(120, 30);
            btnStop.TabIndex = 2;
            btnStop.Text = "Sunucuyu Durdur";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.Location = new Point(410, 18);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Durum: Durduruldu";
            //
            // grpClients
            //
            grpClients.Controls.Add(lvClients);
            grpClients.Controls.Add(lblClientCount);
            grpClients.Location = new Point(12, 55);
            grpClients.Name = "grpClients";
            grpClients.Size = new Size(330, 380);
            grpClients.TabIndex = 3;
            grpClients.TabStop = false;
            grpClients.Text = "Bagli Istemciler";
            //
            // lvClients
            //
            lvClients.Columns.AddRange(new ColumnHeader[] { colUser, colEndPoint, colTime });
            lvClients.FullRowSelect = true;
            lvClients.GridLines = true;
            lvClients.Location = new Point(10, 45);
            lvClients.Name = "lvClients";
            lvClients.Size = new Size(310, 325);
            lvClients.TabIndex = 0;
            lvClients.UseCompatibleStateImageBehavior = false;
            lvClients.View = View.Details;
            //
            // colUser
            //
            colUser.Text = "Kullanici";
            colUser.Width = 90;
            //
            // colEndPoint
            //
            colEndPoint.Text = "IP:Port";
            colEndPoint.Width = 130;
            //
            // colTime
            //
            colTime.Text = "Baglanma";
            colTime.Width = 80;
            //
            // lblClientCount
            //
            lblClientCount.AutoSize = true;
            lblClientCount.Location = new Point(10, 22);
            lblClientCount.Name = "lblClientCount";
            lblClientCount.Text = "Bagli istemci: 0";
            //
            // grpLog
            //
            grpLog.Controls.Add(rtbLog);
            grpLog.Controls.Add(btnSaveLog);
            grpLog.Location = new Point(352, 55);
            grpLog.Name = "grpLog";
            grpLog.Size = new Size(420, 380);
            grpLog.TabIndex = 4;
            grpLog.TabStop = false;
            grpLog.Text = "Sunucu Kayitlari / Mesaj Gecmisi";
            //
            // rtbLog
            //
            rtbLog.BackColor = Color.White;
            rtbLog.Font = new Font("Consolas", 9.5F);
            rtbLog.Location = new Point(10, 22);
            rtbLog.Name = "rtbLog";
            rtbLog.ReadOnly = true;
            rtbLog.Size = new Size(400, 310);
            rtbLog.TabIndex = 0;
            rtbLog.Text = "";
            //
            // btnSaveLog
            //
            btnSaveLog.Location = new Point(10, 340);
            btnSaveLog.Name = "btnSaveLog";
            btnSaveLog.Size = new Size(160, 30);
            btnSaveLog.TabIndex = 1;
            btnSaveLog.Text = "Gecmisi Dosyaya Kaydet";
            btnSaveLog.UseVisualStyleBackColor = true;
            btnSaveLog.Click += btnSaveLog_Click;
            //
            // ServerForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 447);
            Controls.Add(grpLog);
            Controls.Add(grpClients);
            Controls.Add(lblStatus);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(numPort);
            Controls.Add(lblPort);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ServerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 Chat - Sunucu";
            FormClosing += ServerForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
            grpClients.ResumeLayout(false);
            grpClients.PerformLayout();
            grpLog.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPort;
        private NumericUpDown numPort;
        private Button btnStart;
        private Button btnStop;
        private Label lblStatus;
        private GroupBox grpClients;
        private ListView lvClients;
        private ColumnHeader colUser;
        private ColumnHeader colEndPoint;
        private ColumnHeader colTime;
        private Label lblClientCount;
        private GroupBox grpLog;
        private RichTextBox rtbLog;
        private Button btnSaveLog;
    }
}
