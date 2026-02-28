using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtoparkSistemi
{
    internal class Minibüs : Arac
    {
        string yolcuKapasitesi;
        public Minibüs(int Id, string plaka,string yolcuKapasitesi,DateTime girisSaati,bool abonelik) : base(Id, plaka,girisSaati, abonelik)
        {
            this.yolcuKapasitesi = yolcuKapasitesi;
        }
        public override string ToString()
        {
            if(AboneMi)
                return "Minibüs=> " + "Id:" + Id + " Plaka:" + plaka + " Yolcu Kapasitesi: " + yolcuKapasitesi + " Giriş yapma zamanı: " + girisSaati+" Abonelik var.";
            else
                return "Minibüs=> " + "Id:" + Id + " Plaka:" + plaka + " Yolcu Kapasitesi: " + yolcuKapasitesi + " Giriş yapma zamanı: " + girisSaati + " Abonelik yok.";


        }
        public override decimal SaatlikUcret()
        {
            return 100;
        }
    }
}
