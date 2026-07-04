//using System;
//using System.Collections;

//namespace SchoolProject.Nizovi
//{
//    //Array List
//    class NizoviPrimer
//    {
//        List<Prodavnica> prodavnica = new List<Prodavnica>();

//        public class Prodavnica
//        {
//            public string nazivArtikla;
//            public string rokTrajanja;
//            public double cenaArtikla;
//        }

//        public static void Main(string[] args)
//        {
//            NizoviPrimer _primerNiza = new NizoviPrimer();
//            _primerNiza.UnesiArtikal();
//        }

//        public void UnesiArtikal()
//        {
//            Console.WriteLine("1. Unesite novi artikl, 2. Pregledajte artikle");

//            int izbor = Convert.ToInt32(Console.ReadLine());

//            if (izbor == 1)
//            {
//                Prodavnica noviArtikl = new Prodavnica();

//                Console.WriteLine("Unesite naziv artikal : ");
//                noviArtikl.nazivArtikla = Console.ReadLine();

//                Console.WriteLine("Rok trajanja artikla : ");
//                noviArtikl.rokTrajanja = Console.ReadLine();

//                Console.WriteLine("Unesi cenu artikla : ");
//                noviArtikl.cenaArtikla = Convert.ToDouble(Console.ReadLine());

//                // Popunili smo listu
//                prodavnica.Add(noviArtikl);

//                UnesiArtikal();

//            } else if (izbor == 2)
//            {
//                if (prodavnica.Count <= 0)
//                {
//                    Console.WriteLine("Nemate unete vrednosti ");
//                } else
//                {
//                    ProcitajListu();
//                    UnesiArtikal();
//                }

//            }

//        }

//        public void ProcitajListu()
//        {
//            foreach (Prodavnica prodavnica in prodavnica)
//            {
//                Console.WriteLine("Naziv artikla : " + prodavnica.nazivArtikla);
//                Console.WriteLine("Rok trajanja artkla : " + prodavnica.rokTrajanja);
//                Console.WriteLine("Cena artikla : " + prodavnica.cenaArtikla);
//            }
//        }
//    }
//}

