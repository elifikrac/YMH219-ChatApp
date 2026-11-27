using System;
using System.Net.Sockets;

namespace ChatApp
{
    // Sunucuya bağlanan bir istemcinin bilgilerini tutar.
    // Connection sınıfından türetildiği için mesaj gönderip alabilir.
    public class ClientInfo : Connection
    {
        private string username;
        private string address;
        private DateTime connectedTime;

        public ClientInfo(TcpClient acceptedClient) : base(acceptedClient)
        {
            username = "";
            address = acceptedClient.Client.RemoteEndPoint.ToString();
            connectedTime = DateTime.Now;
        }

        public string Username
        {
            get { return username; }
            set { username = value; }
        }

        public string Address
        {
            get { return address; }
        }

        public DateTime ConnectedTime
        {
            get { return connectedTime; }
        }

        // Sunucudaki istemci listesinde görünecek yazı
        public override string ToString()
        {
            return username + "  -  " + address + "  -  " + connectedTime.ToString("HH:mm:ss");
        }
    }
}