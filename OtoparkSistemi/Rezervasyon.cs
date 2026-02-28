using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace OtoparkSistemi
{
    internal class Rezervasyon:Arac
    {
        public const int GunlukRezervasyonLimiti = 10; // günlük en fazla 10 adet rezervasyon oluşturulabilir.

        public Rezervasyon(int Id, string plaka, DateTime girisSaati, bool abonelik) : base(Id, plaka, girisSaati, abonelik) // rezervasyon sınıfı kurucu metodu
        {
        }


       

    }
}
