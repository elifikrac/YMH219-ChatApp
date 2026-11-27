namespace ChatApp
{
    partial class Form1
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
            lblTitle = new System.Windows.Forms.Label();
            btnServer = new System.Windows.Forms.Button();
            btnClient = new System.Windows.Forms.Button();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblTitle.Location = new System.Drawing.Point(12, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(296, 25);
            lblTitle.Text = "Uygulamayı hangi modda açmak istersiniz?";
            //
            // btnServer
            //
            btnServer.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnServer.Location = new System.Drawing.Point(12, 50);
            btnServer.Name = "btnServer";
            btnServer.Size = new System.Drawing.Size(296, 45);
            btnServer.TabIndex = 1;
            btnServer.Text = "Sunucu Olarak Aç";
            btnServer.UseVisualStyleBackColor = true;
            btnServer.Click += new System.EventHandler(btnServer_Click);
            //
            // btnClient
            //
            btnClient.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnClient.Location = new System.Drawing.Point(12, 105);
            btnClient.Name = "btnClient";
            btnClient.Size = new System.Drawing.Size(296, 45);
            btnClient.TabIndex = 2;
            btnClient.Text = "İstemci Olarak Aç";
            btnClient.UseVisualStyleBackColor = true;
            btnClient.Click += new System.EventHandler(btnClient_Click);
            //
            // Form1
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(320, 170);
            Controls.Add(lblTitle);
            Controls.Add(btnServer);
            Controls.Add(btnClient);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "YMH219 - Chat Uygulaması";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnServer;
        private System.Windows.Forms.Button btnClient;
    }
}