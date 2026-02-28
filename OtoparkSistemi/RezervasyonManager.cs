using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtoparkSistemi
{
    internal class RezervasyonManager
{
    public static List<Rezervasyon> Rezervasyonlar = new List<Rezervasyon>();

    //plaka üzerinden indexer ile arama
    public Rezervasyon this[string plaka]
    {
        get 
        { 
            return Rezervasyonlar.FirstOrDefault(r => r.plaka == plaka); 
        }
    }

    // indexer
    
    public Rezervasyon this[int index]
    {
        get 
        { 
            if (index >= 0 && index < Rezervasyonlar.Count)
                return Rezervasyonlar[index];
            return null; 
        }
    }

    public static void RezervasyonEkle(Rezervasyon r)
    {
        Rezervasyonlar.Add(r);
        Logger.LogYaz($"Rezervasyon | Plaka: {r.plaka} | Tarih: {r.girisSaati}");
    }
}

}
