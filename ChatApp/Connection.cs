using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace ChatApp
{
    // Bir TCP bağlantısı üzerinden satır satır mesaj gönderip almayı sağlayan temel sınıf.
    // İstemci bu sınıfı doğrudan kullanır; sunucu tarafındaki ClientInfo bu sınıftan türetilir.
    public class Connection
    {
        protected TcpClient tcpClient;
        protected StreamReader reader;
        protected StreamWriter writer;

        // İstemci tarafı: henüz bağlanmamış boş bir bağlantı
        public Connection()
        {
            tcpClient = new TcpClient();
        }

        // Sunucu tarafı: TcpListener'ın kabul ettiği hazır bağlantı
        public Connection(TcpClient acceptedClient)
        {
            tcpClient = acceptedClient;
            OpenStreams();
        }

        public bool IsConnected
        {
            get { return tcpClient != null && tcpClient.Connected; }
        }

        // Verilen sunucuya bağlanır. Bağlanamazsa hata (exception) fırlatır.
        public async Task ConnectAsync(string host, int port)
        {
            await tcpClient.ConnectAsync(host, port);
            OpenStreams();
        }

        // Ağ akışı üzerinden okuma ve yazma nesnelerini oluşturur.
        protected void OpenStreams()
        {
            NetworkStream stream = tcpClient.GetStream();
            reader = new StreamReader(stream);
            writer = new StreamWriter(stream);
            writer.AutoFlush = true; // her satır hemen gönderilsin
        }

        // Karşı tarafa bir satır gönderir.
        public async Task SendAsync(string text)
        {
            await writer.WriteLineAsync(text);
        }

        // Karşı taraftan bir satır bekler. Bağlantı kapandıysa null döner.
        public async Task<string> ReadLineAsync()
        {
            return await reader.ReadLineAsync();
        }

        // Bağlantıyı kapatır.
        public void Close()
        {
            if (tcpClient != null)
                tcpClient.Close();
        }
    }
}