//using System;

//namespace SchoolProject.OOP.Konstruktori
//{
//    // OOP Konstruktor 
//    class Automobil
//    {

//        public string MarkaVozila;
//        public int GodinaProizvodnje;
//        public double Kilometraza;
//        public string BojaVozila;

//        public Automobil(string markaVozila, int godinaProizvodnje, double kilometraza, string bojaVozila)
//        {
//            MarkaVozila = markaVozila;
//            GodinaProizvodnje = godinaProizvodnje;
//            Kilometraza = kilometraza;
//            BojaVozila = bojaVozila;
//        }

//        public void IspisVozila()
//        {
//            Console.WriteLine(MarkaVozila);
//            Console.WriteLine(GodinaProizvodnje);
//            Console.WriteLine(Kilometraza);
//            Console.WriteLine(BojaVozila);

//        }

//        public static void Main(string[] args)
//        {
//            Console.WriteLine("Unesi marku vozila : ");
//            string markaVozila = Console.ReadLine();

//            Console.WriteLine("Unesi godinu proizvodnje : ");
//            int godinaPro = Convert.ToInt32(Console.ReadLine());

//            Console.WriteLine("Unesi predjene kilometre vozila : ");
//            double km = Convert.ToDouble(Console.ReadLine());

//            Console.WriteLine("Unesi boju vozila : ");
//            string bojaVozila = Console.ReadLine();

//            // Definisan objekat 
//            Automobil automobil = new 
//                Automobil(markaVozila, godinaPro, km, bojaVozila);

//            automobil.IspisVozila();


//        }
//    }
//}

