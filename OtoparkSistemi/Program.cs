using System;
using System.Linq;
using OtoparkSistemi;

namespace OtoparkSistemi
{
    public class Program
    {
        Guid id = Guid.NewGuid(); // benzersiz ıd üretme mantığı

        public static void Main(string[] args)
        {
            int islem;
            List<Arac> otopark = new List<Arac>();                                       
            Console.WriteLine("---- Otopark Sistemine Hoş Geldiniz ----");

            
            do
            {
                Console.WriteLine("\nYapmak istediğiniz işlemi seçiniz:\n1-Araç Giriş\n2-Araç Çıkış\n3-Rezervasyon\n4-Otoparktaki Araçları Görüntüle\n5-Rezervasyonları Görüntüle" +
                    "\n6-İndexer ile rezervasyonları kontrol et\n0-Sistemi Kapat");
                islem = Convert.ToInt32(Console.ReadLine());
                
                
                if (islem == 1) 
                {
                    int aracTipi = 0;
                    string plaka = "";
                    int Id = 0;
                    DateTime girisSaati;

                    do
                    {
                        

                        Console.WriteLine("\n-- Araç Tipi Seçiniz --\n1-Otomobil\n2-Motosiklet\n3-Minibüs");
                        aracTipi = Convert.ToInt32(Console.ReadLine());

                        if (aracTipi == 1) // araç giriş işlemi
                        {
                            Console.WriteLine("Rezervasyonlu bir araç mı? (E/H)");
                            char rezKontrol = Convert.ToChar(Console.ReadLine());
                            do
                            {

                            } while (rezKontrol == 'E' && rezKontrol == 'H');
                            if (rezKontrol == 'E')
                            {

                            }
                            else if (rezKontrol =='H')
                            {

                            }
                            else
                                Console.WriteLine("Yanlış girdi tekrar deneyiniz.");
                            
                            Otopark otopark1 = new Otopark();
                            otopark1.abonelik();  // abonelik var mı yokmu & yoksa oluşturmak ister misiniz.
                            
                            

                            Console.WriteLine("\n- Otomobil Bilgilerini Giriniz -");
                            Id = IdUretici.YeniId();
                            Console.WriteLine("Oluşturulan ID: " + Id);

                            Console.Write("Plaka: ");
                            plaka = Console.ReadLine();

                            string kasaMetni = "";
                            do
                            {
                                Console.WriteLine("Kasa tipi seçiniz:\n1-Sedan\n2-Hatchback\n3-SUV");
                                int kasaTipi = Convert.ToInt32(Console.ReadLine());

                                if (kasaTipi == 1) kasaMetni = "Sedan";
                                else if (kasaTipi == 2) kasaMetni = "Hatchback";
                                else if (kasaTipi == 3) kasaMetni = "SUV";
                                else Console.WriteLine("Hatalı kasa tipi! Tekrar seçiniz.");

                            } while (kasaMetni == "");

                            

                            while (true)
                            {
                                Console.Write("Giriş saati (gg.aa.yyyy ss:dd): ");
                                string input = Console.ReadLine();

                                if (DateTime.TryParse(input, out girisSaati) && girisSaati < DateTime.Now)
                                {
                                    
                                    break; 
                                }
                                else
                                {
                                    Console.WriteLine("Tarih veya saat hatalı! Lütfen tekrar giriniz.");
                                }
                            }


                            Otomobil yeniOto = new Otomobil(Id, plaka, kasaMetni,girisSaati,Arac.AboneMi);
                            otopark.Add(yeniOto);
                            Arac.girisYap(plaka, girisSaati);
                            Console.WriteLine("Kayıt Başarılı:" +plaka+" plakalı "+kasaMetni+ " otomobil sisteme eklendi.");
                        }
                        else if (aracTipi == 2)
                        {
                            Console.WriteLine("\n- Motosiklet Bilgilerini Giriniz -");
                            Id = IdUretici.YeniId();
                            Console.WriteLine("Oluşturulan ID: " + Id);

                            Console.Write("Plaka: ");
                            plaka = Console.ReadLine();

                            
                            string ccMetni="";
                            do
                            {
                                Console.WriteLine("Motosiklet cc değerini giriniz:");
                                int cc = Convert.ToInt32(Console.ReadLine());

                                if (0<cc && cc<125  ) ccMetni = "Düşük cc";
                                else if (125 < cc && cc < 600) ccMetni = "Orta cc";
                                else if (600 < cc && cc < 2000) ccMetni = "Yüksek cc";
                                else Console.WriteLine("CC değeri yanlış girildi.");

                            } while (ccMetni == "");
                            

                            while (true)
                            {
                                Console.Write("Giriş saati (gg.aa.yyyy ss:dd): ");
                                string input = Console.ReadLine();

                                if (DateTime.TryParse(input, out girisSaati) && girisSaati < DateTime.Now)
                                {
                                    break; 
                                }
                                else
                                {
                                    Console.WriteLine("Tarih veya saat hatalı! Lütfen tekrar giriniz.");
                                }
                            }

                            Motosiklet m1 = new Motosiklet(Id, plaka, ccMetni, girisSaati, Arac.AboneMi) ;
                            otopark.Add(m1);
                            Arac.girisYap(plaka,girisSaati);
                            Console.WriteLine("Kayıt Başarılı:" + plaka + " plakalı " + ccMetni + " motosiklet sisteme eklendi.");


                        }
                        else if(aracTipi ==3)
                        {
                            Console.WriteLine("\n- Minibüs Bilgilerini Giriniz -");

                            Id = IdUretici.YeniId();
                            Console.WriteLine("Oluşturulan ID: " + Id);

                            Console.Write("Plaka: ");
                            plaka = Console.ReadLine();


                            string kapasiteMetni = "";
                            do
                            {
                                Console.WriteLine("Minibüs'ün yolcu kapasitesini giriniz:(0-150 arası)");
                                int kapasite = Convert.ToInt32(Console.ReadLine());

                                if (0 < kapasite && kapasite < 20) kapasiteMetni = "Düşük kapasiteli";
                                else if (20 < kapasite && kapasite < 60) kapasiteMetni = "Orta kapasiteli";
                                else if (60 < kapasite && kapasite < 150) kapasiteMetni = "Yüksek kapasiteli";
                                else Console.WriteLine("Kapasite yanlış girildi.");

                            } while (kapasiteMetni == "");
                            

                            while (true)
                            {
                                Console.Write("Giriş saati (gg.aa.yyyy ss:dd): ");
                                string input = Console.ReadLine();

                                if (DateTime.TryParse(input, out girisSaati) && girisSaati < DateTime.Now) 
                                {
                                    break; 
                                }
                                else
                                {
                                    Console.WriteLine("Tarih veya saat hatalı! Lütfen tekrar giriniz.");
                                }
                            }

                            Minibüs mb1 = new Minibüs(Id, plaka, kapasiteMetni,girisSaati,Arac.AboneMi);
                            otopark.Add(mb1);
                            Arac.girisYap(plaka,girisSaati);
                            Console.WriteLine("Kayıt Başarılı:" + plaka + " plakalı " + kapasiteMetni + " minibüs sisteme eklendi.");
                        }
                        else
                        {
                            Console.WriteLine(" Hatalı araç tipi! Tekrar seçiniz.");
                        }

                    } while (aracTipi < 1 || aracTipi > 3); 
                }
                else if (islem == 2) // araç çıkış işlemi
                {

                    if (otopark.Count == 0)
                    {
                        Console.WriteLine("Otoparkta çıkış yapabilecek bir araç yok.");
                    }
                    else
                    {
                        foreach (Arac arac in otopark)
                        {
                            Console.WriteLine(arac);
                        }
                        Console.WriteLine("Çıkış yapmak istediğiniz araca ait Id değerini giriniz: ");
                        int cikisId=Convert.ToInt32(Console.ReadLine());
                        bool bulundu = false;

                        for (int i = 0; i < otopark.Count; i++)
                        {
                            if (otopark[i].Id == cikisId)
                            {
                                Console.WriteLine($"{otopark[i].plaka} plakalı araç otoparktan çıkış yaptı.");
                                DateTime cikisSaati = DateTime.Now;
                                decimal ucret = otopark[i].UcretHesapla(cikisSaati);
                                Console.WriteLine("Ödenmesi gereken ücret= "+ucret +" TL");
                                if(Arac.AboneMi == true)
                                {
                                    GelirLogger.GelirEkle(0);
                                }
                                else
                                {
                                    GelirLogger.GelirEkle(ucret);
                                }

                                otopark.RemoveAt(i);
                                Arac.cikisYap();
                                bulundu = true;
                                break;
                            }
                        }

                        if (!bulundu)
                        {
                            Console.WriteLine("Bu Id'ye sahip araç bulunamadı.");
                        }


                    }
                }

                
                else if (islem == 3) // rezervasyon işlemi
                {

                    Console.WriteLine("-- Rezervasyon İşlemi --");
                    string plaka;

                    int id;
                    DateTime girisSaati;

                    id = IdUretici.YeniId();
                    Console.WriteLine("Oluşturulan ID: " + id);

                    Console.WriteLine("Plaka giriniz:");
                    plaka  = Console.ReadLine();
                    

                    Console.Write("Giriş saati (gg.aa.yyyy ss:dd): ");
                    string input = Console.ReadLine();

                    
                    

                    


                    bool doluMu = RezervasyonManager.Rezervasyonlar.Any(r => r.girisSaati == r.girisSaati); //aynı saate rezervasyon var mı kontrol et
                    while (true)
                    {
                        if (DateTime.TryParse(input, out girisSaati) && girisSaati > DateTime.Now)
                        {
                            int Id = IdUretici.YeniId();
                            
                            Rezervasyon r = new Rezervasyon(Id,plaka,girisSaati,Arac.AboneMi);
                            RezervasyonManager.RezervasyonEkle(r);
                            Console.WriteLine("Rezervasyonunuz eklendi.");
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Tarih veya saat hatalı! Lütfen tekrar giriniz.");
                        }
                    }


                }
                else if (islem == 4) // listeyi görüntüleme işlemi
                {
                    if (otopark.Count == 0)
                    {
                        Console.WriteLine("Otoparkta hiç araç yok.");
                    }
                    else
                    {
                        foreach (Arac arac in otopark)
                        {
                            Console.WriteLine(arac);
                        }
                    }

                }

                else if (islem == 5) // rezervasoynları görüntüle
                {
                    Arac.rezervasyonGoster();
                }

                else if (islem == 6) // indexer üzerinden plaka ile rezervasyonları kontrol et
                {
                    RezervasyonManager rm = new RezervasyonManager();
                    Console.WriteLine("Plaka giriniz:");
                    string arananPlaka = Console.ReadLine();
                    Rezervasyon bulunan = rm[arananPlaka];
                    if (bulunan != null)
                    {
                        Console.WriteLine($"Araç Bulundu! ID: {bulunan.Id}, Giriş Saati: {bulunan.girisSaati}");
                    }
                    else
                    {
                        Console.WriteLine("Bu plakaya ait bir rezervasyon yok.");
                    }
                }

                else if (islem == 0) // sistemi kapat
                {
                    Console.WriteLine("Sistemden çıkılıyor...");
                }
                else // hata
                {
                    Console.WriteLine("İşlem yanlış seçildi!");
                }


            } while (islem != 0); 
        }
    }
}