# YMH219 - İstemci-Sunucu Chat Uygulaması

Nesne Tabanlı Programlama (YMH 219) dersi için geliştirilen, TCP/IP üzerinden çalışan basit bir istemci-sunucu sohbet uygulaması. Aynı uygulama iki kez açılarak biri sunucu, diğeri istemci olarak kullanılır.

## Kullanılan Teknolojiler
- C# / .NET 10.0
- Windows Forms (Button, TextBox, ListBox, Label, MessageBox)
- System.Net.Sockets (TcpListener, TcpClient, NetworkStream)
- System.IO (StreamReader, StreamWriter)
- async / await ile asenkron ağ işlemleri
- Visual Studio 2022
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma
1. Depoyu indirin: `git clone https://github.com/elifikrac/YMH219-ChatApp.git`
2. `ChatApp.slnx` dosyasını Visual Studio ile açın.
3. **Ctrl+F5** ile uygulamayı açın → **Sunucu Olarak Aç** → **Sunucuyu Başlat** (varsayılan port: 5000).
4. Tekrar **Ctrl+F5** ile ikinci bir örnek açın → **İstemci Olarak Aç** → kullanıcı adı yazıp **Bağlan**.
5. Aynı yerel ağdaki başka bir bilgisayardan bağlanmak için istemcide sunucu bilgisayarın IP adresini yazın.

## Temel Özellikler
- Sunucu, belirtilen portta istemci bağlantılarını kabul eder (birden fazla istemci bağlanabilir).
- İstemci kullanıcı adı ile bağlanır.
- Gönderilen ve alınan mesajlar zaman bilgisiyle gösterilir.
- İstemcide **Bağlan**, **Mesaj Gönder** ve **Bağlantıyı Kes** işlevleri vardır.
- Sunucuda bağlı istemcilerin kullanıcı adı, IP:port ve bağlanma saati listelenir.
- Bağlantı hataları (sunucu kapalı, bağlantı koptu vb.) uygulama kapanmadan kullanıcıya bildirilir.

## Sınıf Yapısı
| Sınıf | Görevi |
|---|---|
| `Connection` | TcpClient üzerinden satır satır mesaj gönderip alan temel sınıf |
| `ClientInfo` | `Connection`'dan türetilir; sunucuya bağlı istemcinin kullanıcı adı, adresi ve bağlanma zamanı |
| `MessageFormatter` | Mesajları zaman bilgisiyle biçimlendiren static sınıf |
| `ServerForm` | Sunucu arayüzü: TcpListener ile bağlantı kabul etme, istemci listesi, mesajlar |
| `ClientForm` | İstemci arayüzü: bağlanma, mesaj gönderme/alma, bağlantıyı kesme |
| `Form1` | Başlangıç penceresi (sunucu / istemci seçimi) |

## Ekran Görüntüleri
**Sunucu**

![Sunucu ekranı](screenshots/sunucu.png)

**İstemci**

![İstemci ekranı](screenshots/istemci.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- İstemci mesajları sunucuya iletilir; sunucunun mesajı tüm bağlı istemcilere gönderilir. İstemciler arası doğrudan mesajlaşma (oda / özel mesaj) eklenmemiştir.
- Mesaj geçmişi dosyaya kaydedilmemektedir.
- Farklı bilgisayarlardan bağlanırken Windows Güvenlik Duvarı izni gerekebilir.

## Öğrenci Bilgileri
- **Ad Soyad:** Elif İkra Çakmak
- **Öğrenci No:** 250541010