using System;
using System.Drawing;
using System.Windows.Forms;

namespace ChatApp
{
    // İstemci penceresi: kullanıcı adıyla sunucuya bağlanır ve mesajlaşır.
    public partial class ClientForm : Form
    {
        private Connection connection;   // bağlı değilken null
        private string username;

        public ClientForm()
        {
            InitializeComponent();
            connection = null;
            username = "";
            UpdateStatus();
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            string host = txtServer.Text.Trim();
            string name = txtUsername.Text.Trim();
            int port;

            if (name == "")
            {
                MessageBox.Show("Lütfen bir kullanıcı adı girin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtPort.Text, out port))
            {
                MessageBox.Show("Port bir sayı olmalıdır.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Connection newConnection = new Connection();
            btnConnect.Enabled = false;
            lblStatus.Text = "Durum: Bağlanıyor...";

            try
            {
                await newConnection.ConnectAsync(host, port);
                await newConnection.SendAsync(name); // ilk satır kullanıcı adı
            }
            catch (Exception ex)
            {
                newConnection.Close();
                MessageBox.Show("Sunucuya bağlanılamadı. Sunucunun açık olduğundan emin olun.\n" + ex.Message,
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus();
                return;
            }

            connection = newConnection;
            username = name;
            UpdateStatus();
            AddMessage(MessageFormatter.Info("Sunucuya bağlanıldı (" + host + ":" + port + ")."));
            ReceiveMessages(newConnection);
        }

        // Sunucudan gelen mesajları bağlantı açık olduğu sürece dinler.
        private async void ReceiveMessages(Connection current)
        {
            try
            {
                while (true)
                {
                    string message = await current.ReadLineAsync();
                    if (message == null)
                        break; // sunucu bağlantıyı kapattı

                    AddMessage(MessageFormatter.Format("Sunucu", message));
                }
            }
            catch (Exception)
            {
                // Bağlantı koptu veya kullanıcı "Bağlantıyı Kes" dedi.
            }

            // Kullanıcı kendisi kesmediyse (bağlantı hâlâ bu nesneyse) bilgi ver.
            if (connection == current)
            {
                connection.Close();
                connection = null;
                UpdateStatus();
                AddMessage(MessageFormatter.Info("Sunucu ile bağlantı kesildi."));
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string text = txtMessage.Text.Trim();
            if (text == "" || connection == null)
                return;

            try
            {
                await connection.SendAsync(text);
                AddMessage(MessageFormatter.Format(username + " (ben)", text));
                txtMessage.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mesaj gönderilemedi.\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            Disconnect();
        }

        private void Disconnect()
        {
            if (connection == null)
                return;

            connection.Close();
            connection = null;
            UpdateStatus();
            AddMessage(MessageFormatter.Info("Bağlantı kesildi."));
        }

        private void ClientForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Disconnect();
        }

        private void AddMessage(string text)
        {
            lstMessages.Items.Add(text);
        }

        private void UpdateStatus()
        {
            bool connected = connection != null;
            btnConnect.Enabled = !connected;
            btnDisconnect.Enabled = connected;
            btnSend.Enabled = connected;
            txtServer.Enabled = !connected;
            txtPort.Enabled = !connected;
            txtUsername.Enabled = !connected;

            if (connected)
            {
                lblStatus.Text = "Durum: Bağlı (" + username + ")";
                lblStatus.ForeColor = Color.ForestGreen;
            }
            else
            {
                lblStatus.Text = "Durum: Bağlı değil";
                lblStatus.ForeColor = Color.Firebrick;
            }
        }
    }
}