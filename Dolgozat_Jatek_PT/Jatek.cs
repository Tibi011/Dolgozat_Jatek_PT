using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dolgozat_Jatek_PT
{
     class Jatek
    {
         public Jatek(string nev, string tipus, string platform, int kiev, double ertekeles)
        {
            this.nev = nev;
            this.tipus = tipus;
            this.platform = platform;
            this.kiev = kiev;
            this.ertekeles = ertekeles;
        }

        public string nev { get; set; }
        public string tipus { get; set; }
        public string platform { get; set; }
        public int kiev { get; set; }
        public double ertekeles { get; set; }
    }
}
