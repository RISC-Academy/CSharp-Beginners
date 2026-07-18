//using System;

//namespace KonstruktoriPrimer.MiniBioskop
//{
//    // Primer konstruktora u OOP programiranju
//    public class Filmovi
//    {
//        public string NazivFilma;
//        public string ZanrFilma;

//        public int GodinaIzlaska;
//        public double OcenaFilma;

//        // Definisanje konstruktora klase Filmovi
//        public Filmovi(string nazivFilma, string zanrFilma, int godinaIzlaska, double ocenaFilma)
//        {
//            // Atributi klase Filmovi 
//            NazivFilma = nazivFilma;
//            ZanrFilma = zanrFilma;
//            GodinaIzlaska = godinaIzlaska;
//            OcenaFilma = ocenaFilma;    
//        }

//        public class KucniBioskop
//        {
//            public List<Filmovi> filmovi = new List<Filmovi>();

//        public static void Main(string[] args)
//        {
//                KucniBioskop kucniBioskop = new KucniBioskop();

//                while (true)
//                {
//                    Console.WriteLine("1. Dodaj film ili 2. Pregledaj listu dostupnih filmova ");
//                    int izbor = Convert.ToInt32(Console.ReadLine());

//                    if (izbor == 1)
//                    {
//                        Console.WriteLine("Unesite naziv filma : ");
//                        string nazivFilma = Console.ReadLine();

//                        Console.WriteLine(nazivFilma + " Unesite zanr filma : ");
//                        string zanrFilma = Console.ReadLine();

//                        Console.WriteLine(nazivFilma + " Unesite godinu izlaska filma : ");
//                        int godina = Convert.ToInt32(Console.ReadLine());

//                        Console.WriteLine(nazivFilma + " Unesite ocenu filma : ");
//                        double ocena = Convert.ToDouble(Console.ReadLine());

//                        // Kreiranje jednog objekta klase Filmovi
//                        Filmovi noviFilm = new Filmovi(nazivFilma, zanrFilma, godina, ocena);

//                        kucniBioskop.filmovi.Add(noviFilm);
//                    }
//                    else if (izbor == 2)
//                    {

//                        foreach (Filmovi f in kucniBioskop.filmovi)
//                        {
//                            Console.WriteLine("Naziv filma: " + f.NazivFilma);
//                            Console.WriteLine("Zanr filma: " + f.ZanrFilma);
//                            Console.WriteLine("Godina izlaska: " + f.GodinaIzlaska);
//                            Console.WriteLine("Ocena filma: " + f.OcenaFilma);
//                            Console.WriteLine("-----------------------------");
//                        }
//                    }
//                }

//            }
//        }

//    }
//}