using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektOOP_Banka
{
    class Ucet
    {
        public int CisloUctu { get; set; }
        public string JmenoMajitele { get; set; }
        public double Zustatek { get; set; }

        public Ucet(int cisloUctu, string JmenoCapka, double zustatek)
        {
            this.CisloUctu = cisloUctu;
            this.JmenoMajitele = JmenoCapka;
            this.Zustatek = zustatek;
        }

        public void VypisInfo()
        {
            Console.WriteLine($"Ucet: {CisloUctu} | Majitel: {JmenoMajitele} | Zustatek: {Zustatek} Kč");
        }

        public void Vlozit(double castka)
        {
            Zustatek += castka;
            Console.WriteLine($"vlozil jsi {castka} Kč.");
        }
    }
}