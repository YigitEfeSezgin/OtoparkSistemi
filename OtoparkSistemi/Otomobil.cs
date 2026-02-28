using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace OtoparkSistemi
{
    internal class Otomobil : Arac
    {

        string kasaTipi;
        public Otomobil(int Id, string plaka, string kasaTipi, DateTime girisSaati, bool abonelik) : base(Id, plaka, girisSaati, abonelik)
        {
            this.kasaTipi = kasaTipi;
        }
        public override string ToString()
        {
            if(AboneMi)
                return "Otomobil=> " + "Id:" + Id + " Plaka:" + plaka + " Kasa Tipi: " + kasaTipi + " Giriş yapma zamanı: " + girisSaati+" Abonelik var.";
            else
                return "Otomobil=> " + "Id:" + Id + " Plaka:" + plaka + " Kasa Tipi: " + kasaTipi + " Giriş yapma zamanı: " + girisSaati+" Abonelik yok.";

        }
        public override decimal SaatlikUcret()  
        {
            return 60;
        }

    }
}
