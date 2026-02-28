using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.IO;

namespace OtoparkSistemi
{
    

    public static class DolulukLogger
    {
        private static string klasor = "DolulukLoglari";

        public static void Logla(int toplamKapasite, int musaitAlan)
        {
            if (!Directory.Exists(klasor))
                Directory.CreateDirectory(klasor);

            string dosyaAdi = $"doluluk_{DateTime.Now:yyyy_MM_dd}.txt";
            string yol = Path.Combine(klasor, dosyaAdi);

            int doluAlan = toplamKapasite - musaitAlan;
            double oran = (double)doluAlan / toplamKapasite * 100;

            string satir =
                $"{DateTime.Now:HH:mm:ss}  Dolu: {doluAlan}/{toplamKapasite}  ";

            File.AppendAllText(yol, satir + Environment.NewLine);
        }
    }

}
