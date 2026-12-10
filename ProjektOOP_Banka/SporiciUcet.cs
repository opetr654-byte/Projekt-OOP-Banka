using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjektOOP_Banka
{
    class SporiciUcet : Ucet
    {
        public double UrokovaSazba { get; set; }

        public SporiciUcet(int cisloUctu, string jmenoMajitele, double zustatek, double urokovaSazba)
            : base(cisloUctu, jmenoMajitele, zustatek)
        {
            this.UrokovaSazba = urokovaSazba;
        }

        public void VypisInfo()
        {
            Console.WriteLine($"(Sporici ucet) {CisloUctu} | Majitel: {JmenoMajitele} " +
                              $"| Penize: {Zustatek} Kč | urok: {UrokovaSazba}%");
        }
    }
}
