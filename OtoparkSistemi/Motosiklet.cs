using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtoparkSistemi
{
    internal class Motosiklet : Arac
    {
        string ccdegeri;
        public Motosiklet(int Id, string plaka, string ccdegeri, DateTime girisSaati,bool abonelik) : base(Id, plaka, girisSaati,abonelik)
        {
            this.ccdegeri = ccdegeri;
        }

        public override string ToString()
        {
            if(AboneMi)
                return "Motosiklet=> " + "Id:" + Id + " Plaka:" + plaka + " CC Değeri: " + ccdegeri+" Giriş yapma zamanı: "+girisSaati+" Abonelik var.";
            else
                return "Motosiklet=> " + "Id:" + Id + " Plaka:" + plaka + " CC Değeri: " + ccdegeri + " Giriş yapma zamanı: " + girisSaati + " Abonelik yok.";
        }
        public override decimal SaatlikUcret()
        {
            return 30;
        }
    }
}
