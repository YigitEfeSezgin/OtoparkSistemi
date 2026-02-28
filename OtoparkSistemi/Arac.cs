

namespace OtoparkSistemi
{
    internal abstract class Arac
    {
        public int Id;
        public string plaka;
        public bool abonelik;
        protected static int musaitAlanSayisi = 20;
        public DateTime girisSaati;
        DateTime cikisSaati = DateTime.Now;
        public static bool AboneMi;
        public Arac(int Id, string plaka, DateTime girisSaati, bool abonelik) // kurucu metod
        {
            this.Id = Id;
            this.plaka = plaka;
            this.girisSaati = girisSaati;
            this.abonelik = abonelik;
        }

        public virtual decimal SaatlikUcret() // alt sınıfların ezerek değiştirebileceği saatlik ücret  
        {
            return 40;
        }
        public virtual decimal GunlukUcret()
        {
            return SaatlikUcret() * 10; // günlük tavan
        }



        public decimal UcretHesapla(DateTime cikisSaati)
        {
            TimeSpan sure = cikisSaati - girisSaati;

            if (sure.TotalMinutes <= 0 || AboneMi)
                return 0;

            int toplamSaat = (int)Math.Ceiling(sure.TotalHours);

            int gun = toplamSaat / 24;
            int kalanSaat = toplamSaat % 24;

            decimal ucret = gun * GunlukUcret();

            if (kalanSaat > 0)
            {
                decimal gunlukTavan = GunlukUcret();
                decimal saatlikUcret = kalanSaat * SaatlikUcret();

                ucret += Math.Min(saatlikUcret, gunlukTavan);
            }

            return ucret;
        }

        public void parkAlaniGereksinimleri()
        {

        }

        public static void girisYap(string plaka, DateTime girisSaati)
        {
            // Indexer'ı kullanmak için bir örnek oluşturuyoruz
            RezervasyonManager rm = new RezervasyonManager();

            // Indexer sayesinde plakayı doğrudan sorguluyoruz
            Rezervasyon rez = rm[plaka];

            // Rezervasyon var mı ve saati uygun mu kontrolü
            if (rez != null && rez.girisSaati.Date == girisSaati.Date)
            {
                Console.WriteLine("\nRezervasyon bulundu. Giriş yapılıyor.");
                RezervasyonManager.Rezervasyonlar.Remove(rez);
                musaitAlanSayisi--;

                Console.WriteLine("Kalan boş alan: " + musaitAlanSayisi);
                Logger.LogYaz($"Araç Girişi | Plaka: {plaka} | Saat: {girisSaati} | Durum: Rezervasyonlu");
                DolulukLogger.Logla(musaitAlanSayisi, musaitAlanSayisi);
                return;
            }

            // Rezervasyonsuz giriş
            if (musaitAlanSayisi > 0)
            {
                Console.WriteLine("\nRezervasyonsuz giriş yapıldı.");
                musaitAlanSayisi--;

                Console.WriteLine("Kalan boş alan: " + musaitAlanSayisi);
                Logger.LogYaz($"Araç Girişi | Plaka: {plaka} | Saat: {girisSaati} | Durum: Rezervasyonsuz");
                DolulukLogger.Logla(musaitAlanSayisi, musaitAlanSayisi);
            }
            else
            {
                Console.WriteLine("Otopark dolu. Giriş yapılamaz.");
                Logger.LogYaz($"Giriş yapılamadı -> Plaka: {plaka} | Sebep: Otopark Dolu");
            }
        }

        public static void rezervasyonGoster()
        {
            if (RezervasyonManager.Rezervasyonlar.Count == 0)
            {
                Console.WriteLine("Hiç rezervasyon yok.");
                return;
            }

            Console.WriteLine("\n--- REZERVASYON LİSTESİ ---");

            // Listeyi hala foreach ile dönmek en mantıklısıdır, 
            // ancak tekil bir kayda ID ile bakmak isteseydiniz yine indexer kullanabilirdik.
            foreach (var r in RezervasyonManager.Rezervasyonlar)
            {
                Console.WriteLine(
                    $"ID: {r.Id} | Plaka: {r.plaka} | Giriş: {r.girisSaati:dd.MM.yyyy HH:mm} | Abone: {(r.abonelik ? "Evet" : "Hayır")}"
                );
            }
        }



        public static void cikisYap()
        {
            Console.WriteLine("Çıkış Yapıldı");
            musaitAlanSayisi++;
            Console.WriteLine("Kalan boş alan sayısı:" + musaitAlanSayisi);
            Logger.LogYaz("Araç çıkışı gerçekleşti.");

            DateTime cikisSaati = DateTime.Now;
            DolulukLogger.Logla(musaitAlanSayisi, musaitAlanSayisi);



        }
        


        
    }
}
