using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fuggohidak
{
    public class Fuggohid
    {
        public int Helyezes { get; set; }
        public string Nev { get; set; }
        public string Hely { get; set; }
        public string Orszag { get; set; }
        public int Hossz { get; set; }
        public int AtadasEv { get; set; }
        public Fuggohid(string fajlSor) 
        {
            string[] adatok = fajlSor.Split('\t');

            Helyezes = int.Parse(adatok[0]);
            Nev = adatok[1];
            Hely = adatok[2];
            Orszag = adatok[3];
            Hossz = int.Parse(adatok[4]);
            AtadasEv = int.Parse(adatok[5]);
        }
    }
}
