using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

namespace ProjektOOP_Banka
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Ucet> seznamUctu = new List<Ucet>();
            bool beziAplikace = true;

            while (beziAplikace)
            {
                Console.Clear();
                Console.WriteLine(" Banka Čajová Krysa");
                Console.WriteLine();
                Console.WriteLine("1. Zalozit bezny ucet");
                Console.WriteLine("2. Zalozit sporici ucet");
                Console.WriteLine("3. Vypsat vsechny ucty");
                Console.WriteLine("4. Investice");
                Console.WriteLine("5. Amen Konec Hotovo");
                Console.Write("Vyber si moznost");
                Console.WriteLine();

                string volba = Console.ReadLine();

                switch (volba)
                {
                    case "1":
                        PridatBeznyUcet(seznamUctu);
                        break;
                    case "2":
                        PridatSporiciUcet(seznamUctu);
                        break;
                    case "3":
                        VypsatUcty(seznamUctu);
                        break;
                    case "4":
                        Investice(seznamUctu);
                        break;
                    case "5":
                        beziAplikace = false;
                        Console.WriteLine("uz tenhle rok zklapnem zdechnem a uz to bude jinac");
                        break;
                    default:
                        Console.WriteLine("Neplatná volba, klikni na neco pro pokracovani");
                        Console.ReadKey();
                        break;
                }
            }
        }
        static void PridatBeznyUcet(List<Ucet> ucty)
        {
            Console.Clear();
            Console.Write("Zadej cislo uctu: ");
            string cislo = Console.ReadLine();
            Console.Write("jmeno majitele: ");
            string jmeno = Console.ReadLine();
            Console.Write("Kolik budez mit ze zacatku penez: ");
            string zustatek = Console.ReadLine();
            Ucet novyUcet = new Ucet(int.Parse(cislo), jmeno, double.Parse(zustatek));

            ucty.Add(novyUcet);
            Console.WriteLine("Ted mas svuj vlastni ucet");
            Console.WriteLine("Klikni na neco pro pokracovani");
            Console.ReadKey();
        }

        static void PridatSporiciUcet(List<Ucet> ucty)
        {
            Console.Clear();
            Console.Write("Zadej cislo uctu: ");
            string cislo = Console.ReadLine();
            Console.Write("jmeno majitele: ");
            string jmeno = Console.ReadLine();

            Console.Write("Kolik budez mit ze zacatku penez: ");
            string zustatek = Console.ReadLine();
            Console.Write("Kolik urok: ");
            string urok = Console.ReadLine();

            SporiciUcet sporici = new SporiciUcet(int.Parse(cislo), jmeno, double.Parse(zustatek), double.Parse(urok));
            ucty.Add(sporici);

            Console.WriteLine("Ted mas svuj vlastni sporici ucet");
            Console.WriteLine("Klikni na neco pro pokracovani");
            Console.ReadKey();
        }

        static void VypsatUcty(List<Ucet> ucty)
        {
            Console.Clear();
            Console.WriteLine("Vsechny ucty:");
            if (ucty.Count == 0)
            {
                Console.WriteLine("Nemas zadni vytvoreny");
            }
            else
            {
                for (int i = 0; i < ucty.Count; i++)
                {
                    Console.Write($"{i + 1}. ");
                    ucty[i].VypisInfo();
                }
            }
            Console.WriteLine("Klikni na neco pro pokracovani");
            Console.ReadKey();
        }

        static void VlozitPenize(List<Ucet> ucty)
        {
            Console.Clear();
            
            Console.ReadKey();
        }

        static void Investice(List<Ucet> ucty)
        {
            Console.Clear();
            bool beziInvestice = true;

            

            Console.WriteLine("1. Investice do ");
            Console.WriteLine("2. Zpet");
            string volba = Console.ReadLine();

            string FirmaPM = "Prošlé Mléko";
            string FirmaB = "Běžný Bagr";
            string FirmaSKG = "Studio Karla Gotta";

            Random Firma = new Random();
            Firma.Next(1, 3);
            if (Firma.Next(1, 3) == 1)
            {
                Console.WriteLine($"Investice do firmy {FirmaPM}");
            }
            else if(Firma.Next(1, 3) == 2)
            {
                Console.WriteLine($"Investice do firmy {FirmaB}");
            }
            else
            {
                Console.WriteLine($"Investice do firmy {FirmaSKG}");
            }


            switch (volba)
            {
                case "1":
                    Random InvesticeVydelek = new Random();
                    InvesticeVydelek.Next(1, 10);
                    if (InvesticeVydelek.Next(1, 10) <= 5)
                    {
                        Console.WriteLine($"Investice do firmy {Firma}se podarila vydelal jsi {InvesticeVydelek.Next(100, 1000)} Kč");
                    }
                    else
                    {
                        Console.WriteLine($"Investice do firmy {Firma}se nepodarila");

                    }

                    break;
                case "2":
                    beziInvestice = false;
                    break;
                default:
                    Console.WriteLine("Neplatná volba, klikni na neco pro pokracovani");
                    Console.ReadKey();
                    break;
            }

            Console.WriteLine("Klikni na neco pro pokracovani");
            Console.ReadKey();
        }
    }
}