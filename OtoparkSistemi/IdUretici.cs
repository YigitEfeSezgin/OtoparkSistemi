using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtoparkSistemi
{
    public static class IdUretici // benzersiz ıd üretme    
    {
        private static int _sonId = 0;

        public static int YeniId()
        {
            _sonId++;
            return _sonId;
        }
    }

}
