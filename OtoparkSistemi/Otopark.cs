using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtoparkSistemi
{
    internal class Otopark
    {

        List<Otopark> otopark = new List<Otopark>();
        public void listeyeKaydet()
        {
            otopark.Add(this);
        }
        public void abonelik()
        {
            char abonelik;
            char abonelikOlustur;
            do
            {

                Console.WriteLine("Abonelik var mı? (E/H)");
                abonelik = Convert.ToChar(Console.ReadLine());
                if (abonelik == 'E' || abonelik == 'H')
                {
                    if (abonelik == 'E')
                        Arac.AboneMi = true;
                    else
                    {
                        do
                        {
                            Console.WriteLine("Abonelik oluşturnak ister misiniz? (E/H)");
                            abonelikOlustur = Convert.ToChar(Console.ReadLine());
                            if (abonelikOlustur == 'E')
                            {
                                Console.WriteLine("Abonelik ücreti 3000 TL\nAboneliğiniz oluşturuldu.");
                                GelirLogger.GelirEkle(3000);
                                Arac.AboneMi = true;
                            }
                            else if (abonelikOlustur == 'H')
                            {
                                Arac.AboneMi = false;
                            }
                            else
                                Console.WriteLine("Yanlış girdi");

                        } while (abonelikOlustur != 'E' && abonelikOlustur != 'H');




                    }


                }
                else
                    Console.WriteLine("abonelik yanlış girildi");

            } while (abonelik != 'E' && abonelik != 'H');
        }

    }
}
