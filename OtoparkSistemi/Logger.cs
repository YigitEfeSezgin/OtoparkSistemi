using System;
using System.IO;

public static class Logger
{
    private static string logKlasoru = "Logs";

    public static void LogYaz(string mesaj)
    {
        // Logs klasörü yoksa oluştur
        if (!Directory.Exists(logKlasoru))
            Directory.CreateDirectory(logKlasoru);

        // Günlük log dosyası adı
        string dosyaAdi = $"log_{DateTime.Now:yyyy_MM_dd}.txt";
        string dosyaYolu = Path.Combine(logKlasoru, dosyaAdi);

        // Log formatı
        string logSatiri = $"{DateTime.Now} - {mesaj}";

        File.AppendAllText(dosyaYolu, logSatiri + Environment.NewLine);
    }
}