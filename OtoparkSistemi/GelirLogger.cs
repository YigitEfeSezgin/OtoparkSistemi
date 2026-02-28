using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.IO;

namespace OtoparkSistemi
{
    

    public static class GelirLogger // günlük gelirlerin loglanması
    {
        private static string klasor = "GunlukGelirler";

        public static void GelirEkle(decimal tutar)
        {
            if (!Directory.Exists(klasor))
                Directory.CreateDirectory(klasor);

            string dosyaAdi = $"gelir_{DateTime.Now:yyyy_MM_dd}.txt";
            string yol = Path.Combine(klasor, dosyaAdi);

            string satir = $"{DateTime.Now:HH:mm:ss}  Tutar: {tutar} TL";

            File.AppendAllText(yol, satir + Environment.NewLine);
        }
    }

}
