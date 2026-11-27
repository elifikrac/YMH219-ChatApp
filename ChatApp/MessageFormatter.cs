using System;

namespace ChatApp
{
    // Mesajları ekranda zaman bilgisiyle göstermek için yardımcı sınıf.
    public static class MessageFormatter
    {
        // Örnek: [15:20:31] elif: Merhaba
        public static string Format(string sender, string text)
        {
            return "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + sender + ": " + text;
        }

        // Örnek: [15:20:31] * elif bağlandı
        public static string Info(string text)
        {
            return "[" + DateTime.Now.ToString("HH:mm:ss") + "] * " + text;
        }
    }
}