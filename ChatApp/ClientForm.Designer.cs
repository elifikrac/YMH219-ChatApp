namespace ChatApp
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
            lblServer = new System.Windows.Forms.Label();
            txtServer = new System.Windows.Forms.TextBox();
            lblPort = new System.Windows.Forms.Label();
            txtPort = new System.Windows.Forms.TextBox();
            lblUsername = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            btnConnect = new System.Windows.Forms.Button();
            btnDisconnect = new System.Windows.Forms.Button();
            lblStatus = new System.Windows.Forms.Label();
            lstMessages = new System.Windows.Forms.ListBox();
            txtMessage = new System.Windows.Forms.TextBox();
            btnSend = new System.Windows.Forms.Button();
            SuspendLayout();
            //
            // lblServer
            //
            lblServer.AutoSize = true;
            lblServer.Location = new System.Drawing.Point(12, 17);
            lblServer.Name = "lblServer";
            lblServer.Text = "Sunucu IP:";
            //
            // txtServer
            //
            txtServer.Location = new System.Drawing.Point(85, 13);
            txtServer.Name = "txtServer";
            txtServer.Size = new System.Drawing.Size(110, 23);
            txtServer.TabIndex = 1;
            txtServer.Text = "127.0.0.1";
            //
            // lblPort
            //
            lblPort.AutoSize = true;
            lblPort.Location = new System.Drawing.Point(205, 17);
            lblPort.Name = "lblPort";
            lblPort.Text = "Port:";
            //
            // txtPort
            //
            txtPort.Location = new System.Drawing.Point(243, 13);
            txtPort.Name = "txtPort";
            txtPort.Size = new System.Drawing.Size(60, 23);
            txtPort.TabIndex = 3;
            txtPort.Text = "5000";
            //
            // lblUsername
            //
            lblUsername.AutoSize = true;
            lblUsername.Location = new System.Drawing.Point(315, 17);
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Kullanıcı adı:";
            //
            // txtUsername
            //
            txtUsername.Location = new System.Drawing.Point(400, 13);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(148, 23);
            txtUsername.TabIndex = 5;
            //
            // btnConnect
            //
            btnConnect.Location = new System.Drawing.Point(12, 48);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new System.Drawing.Size(130, 28);
            btnConnect.TabIndex = 6;
            btnConnect.Text = "Bağlan";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += new System.EventHandler(btnConnect_Click);
            //
            // btnDisconnect
            //
            btnDisconnect.Location = new System.Drawing.Point(148, 48);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new System.Drawing.Size(130, 28);
            btnDisconnect.TabIndex = 7;
            btnDisconnect.Text = "Bağlantıyı Kes";
            btnDisconnect.UseVisualStyleBackColor = true;
            btnDisconnect.Click += new System.EventHandler(btnDisconnect_Click);
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblStatus.Location = new System.Drawing.Point(290, 54);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Durum: Bağlı değil";
            //
            // lstMessages
            //
            lstMessages.IntegralHeight = false;
            lstMessages.HorizontalScrollbar = true;
            lstMessages.Location = new System.Drawing.Point(12, 88);
            lstMessages.Name = "lstMessages";
            lstMessages.Size = new System.Drawing.Size(536, 320);
            lstMessages.TabIndex = 9;
            //
            // txtMessage
            //
            txtMessage.Location = new System.Drawing.Point(12, 420);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new System.Drawing.Size(413, 23);
            txtMessage.TabIndex = 10;
            //
            // btnSend
            //
            btnSend.Location = new System.Drawing.Point(433, 417);
            btnSend.Name = "btnSend";
            btnSend.Size = new System.Drawing.Size(115, 28);
            btnSend.TabIndex = 11;
            btnSend.Text = "Mesaj Gönder";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += new System.EventHandler(btnSend_Click);
            //
            // ClientForm
            //
            AcceptButton = btnSend;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(560, 460);
            Controls.Add(lblServer);
            Controls.Add(txtServer);
            Controls.Add(lblPort);
            Controls.Add(txtPort);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(btnConnect);
            Controls.Add(btnDisconnect);
            Controls.Add(lblStatus);
            Controls.Add(lstMessages);
            Controls.Add(txtMessage);
            Controls.Add(btnSend);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ClientForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "YMH219 - Chat İstemcisi";
            FormClosing += new System.Windows.Forms.FormClosingEventHandler(ClientForm_FormClosing);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ListBox lstMessages;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnSend;
    }
}