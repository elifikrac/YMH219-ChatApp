using System;
using System.Collections;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;

namespace ChatApp
{
    // Sunucu penceresi: istemcileri kabul eder, bağlı istemcileri ve mesajları listeler.
    public partial class ServerForm : Form
    {
        private TcpListener listener;
        private ArrayList clients;   // bağlı istemciler (ClientInfo nesneleri)
        private bool isRunning;

        public ServerForm()
        {
            InitializeComponent();
            clients = new ArrayList();
            isRunning = false;
            UpdateStatus();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            int port;
            if (!int.TryParse(txtPort.Text, out port) || port < 1024 || port > 65535)
            {
                MessageBox.Show("Lütfen 1024 ile 65535 arasında bir port girin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sunucu başlatılamadı (port kullanımda olabilir).\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            isRunning = true;
            UpdateStatus();
            AddMessage(MessageFormatter.Info("Sunucu " + port + " portunda başlatıldı."));
            AcceptClients();
        }

        // Sunucu çalıştığı sürece yeni istemcileri kabul eder.
        private async void AcceptClients()
        {
            while (isRunning)
            {
                TcpClient tcpClient;
                try
                {
                    tcpClient = await listener.AcceptTcpClientAsync();
                }
                catch (Exception)
                {
                    break; // sunucu durdurulduğunda buraya düşer
                }
                HandleClient(tcpClient);
            }
        }

        // Tek bir istemciden gelen mesajları okur.
        private async void HandleClient(TcpClient tcpClient)
        {
            ClientInfo client = new ClientInfo(tcpClient);

            try
            {
                // İstemcinin gönderdiği ilk satır kullanıcı adıdır.
                string username = await client.ReadLineAsync();
                if (username == null || username.Trim() == "")
                {
                    client.Close();
                    return;
                }

                client.Username = username.Trim();
                clients.Add(client);
                RefreshClientList();
                AddMessage(MessageFormatter.Info(client.Username + " (" + client.Address + ") bağlandı."));
                await client.SendAsync("Hoş geldin " + client.Username + "!");

                while (true)
                {
                    string message = await client.ReadLineAsync();
                    if (message == null)
                        break; // istemci bağlantıyı kesti

                    AddMessage(MessageFormatter.Format(client.Username, message));
                }
            }
            catch (Exception)
            {
                // Bağlantı beklenmedik şekilde koptu; aşağıda listeden çıkarılır.
            }

            if (clients.Contains(client))
            {
                clients.Remove(client);
                RefreshClientList();
                AddMessage(MessageFormatter.Info(client.Username + " bağlantıyı kesti."));
            }
            client.Close();
        }

        // Sunucu adına tüm bağlı istemcilere mesaj gönderir.
        private async void btnSend_Click(object sender, EventArgs e)
        {
            string text = txtMessage.Text.Trim();
            if (text == "")
                return;

            if (clients.Count == 0)
            {
                MessageBox.Show("Mesaj gönderilecek bağlı istemci yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            for (int i = 0; i < clients.Count; i++)
            {
                ClientInfo client = (ClientInfo)clients[i];
                try
                {
                    await client.SendAsync(text);
                }
                catch (Exception)
                {
                    // Bu istemcinin bağlantısı kopmuş; okuma döngüsü onu listeden çıkaracak.
                }
            }

            AddMessage(MessageFormatter.Format("Sunucu", text));
            txtMessage.Text = "";
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            StopServer();
        }

        private void StopServer()
        {
            if (!isRunning)
                return;

            isRunning = false;
            listener.Stop();

            for (int i = 0; i < clients.Count; i++)
            {
                ClientInfo client = (ClientInfo)clients[i];
                client.Close();
            }
            clients.Clear();

            RefreshClientList();
            UpdateStatus();
            AddMessage(MessageFormatter.Info("Sunucu durduruldu."));
        }

        private void ServerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopServer();
        }

        // Bağlı istemci listesini yeniler.
        private void RefreshClientList()
        {
            lstClients.Items.Clear();
            for (int i = 0; i < clients.Count; i++)
            {
                lstClients.Items.Add(clients[i].ToString());
            }
            lblClients.Text = "Bağlı İstemciler (" + clients.Count + ")";
        }

        private void AddMessage(string text)
        {
            lstMessages.Items.Add(text);
        }

        private void UpdateStatus()
        {
            btnStart.Enabled = !isRunning;
            btnStop.Enabled = isRunning;
            btnSend.Enabled = isRunning;
            txtPort.Enabled = !isRunning;

            if (isRunning)
            {
                lblStatus.Text = "Durum: Çalışıyor";
                lblStatus.ForeColor = Color.ForestGreen;
            }
            else
            {
                lblStatus.Text = "Durum: Kapalı";
                lblStatus.ForeColor = Color.Firebrick;
            }
        }
    }
}