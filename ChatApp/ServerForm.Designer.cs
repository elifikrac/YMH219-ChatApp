namespace ChatApp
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
            lblPort = new System.Windows.Forms.Label();
            txtPort = new System.Windows.Forms.TextBox();
            btnStart = new System.Windows.Forms.Button();
            btnStop = new System.Windows.Forms.Button();
            lblStatus = new System.Windows.Forms.Label();
            lblClients = new System.Windows.Forms.Label();
            lstClients = new System.Windows.Forms.ListBox();
            lblMessages = new System.Windows.Forms.Label();
            lstMessages = new System.Windows.Forms.ListBox();
            txtMessage = new System.Windows.Forms.TextBox();
            btnSend = new System.Windows.Forms.Button();
            SuspendLayout();
            //
            // lblPort
            //
            lblPort.AutoSize = true;
            lblPort.Location = new System.Drawing.Point(12, 17);
            lblPort.Name = "lblPort";
            lblPort.Text = "Port:";
            //
            // txtPort
            //
            txtPort.Location = new System.Drawing.Point(50, 13);
            txtPort.Name = "txtPort";
            txtPort.Size = new System.Drawing.Size(70, 23);
            txtPort.TabIndex = 1;
            txtPort.Text = "5000";
            //
            // btnStart
            //
            btnStart.Location = new System.Drawing.Point(130, 11);
            btnStart.Name = "btnStart";
            btnStart.Size = new System.Drawing.Size(130, 28);
            btnStart.TabIndex = 2;
            btnStart.Text = "Sunucuyu Başlat";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += new System.EventHandler(btnStart_Click);
            //
            // btnStop
            //
            btnStop.Location = new System.Drawing.Point(266, 11);
            btnStop.Name = "btnStop";
            btnStop.Size = new System.Drawing.Size(130, 28);
            btnStop.TabIndex = 3;
            btnStop.Text = "Sunucuyu Durdur";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += new System.EventHandler(btnStop_Click);
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblStatus.Location = new System.Drawing.Point(410, 17);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Durum: Kapalı";
            //
            // lblClients
            //
            lblClients.AutoSize = true;
            lblClients.Location = new System.Drawing.Point(12, 52);
            lblClients.Name = "lblClients";
            lblClients.Text = "Bağlı İstemciler (0)";
            //
            // lstClients
            //
            lstClients.IntegralHeight = false;
            lstClients.Location = new System.Drawing.Point(12, 72);
            lstClients.Name = "lstClients";
            lstClients.Size = new System.Drawing.Size(300, 375);
            lstClients.TabIndex = 6;
            //
            // lblMessages
            //
            lblMessages.AutoSize = true;
            lblMessages.Location = new System.Drawing.Point(325, 52);
            lblMessages.Name = "lblMessages";
            lblMessages.Text = "Mesajlar";
            //
            // lstMessages
            //
            lstMessages.IntegralHeight = false;
            lstMessages.HorizontalScrollbar = true;
            lstMessages.Location = new System.Drawing.Point(325, 72);
            lstMessages.Name = "lstMessages";
            lstMessages.Size = new System.Drawing.Size(423, 335);
            lstMessages.TabIndex = 8;
            //
            // txtMessage
            //
            txtMessage.Location = new System.Drawing.Point(325, 418);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new System.Drawing.Size(300, 23);
            txtMessage.TabIndex = 9;
            //
            // btnSend
            //
            btnSend.Location = new System.Drawing.Point(633, 415);
            btnSend.Name = "btnSend";
            btnSend.Size = new System.Drawing.Size(115, 28);
            btnSend.TabIndex = 10;
            btnSend.Text = "Mesaj Gönder";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += new System.EventHandler(btnSend_Click);
            //
            // ServerForm
            //
            AcceptButton = btnSend;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(760, 460);
            Controls.Add(lblPort);
            Controls.Add(txtPort);
            Controls.Add(btnStart);
            Controls.Add(btnStop);
            Controls.Add(lblStatus);
            Controls.Add(lblClients);
            Controls.Add(lstClients);
            Controls.Add(lblMessages);
            Controls.Add(lstMessages);
            Controls.Add(txtMessage);
            Controls.Add(btnSend);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ServerForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "YMH219 - Chat Sunucusu";
            FormClosing += new System.Windows.Forms.FormClosingEventHandler(ServerForm_FormClosing);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblClients;
        private System.Windows.Forms.ListBox lstClients;
        private System.Windows.Forms.Label lblMessages;
        private System.Windows.Forms.ListBox lstMessages;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnSend;
    }
}