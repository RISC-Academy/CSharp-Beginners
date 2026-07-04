//using System;
//using System.Reflection.PortableExecutable;

//namespace SchoolProject.Prodavnica
//{
//    public class MiniShop
//    {
//        int mleko;
//        int jaje;
//        int jabuke;
//        int sapun;

//        // Cene artikala
//        double cenaMleka = 100.51;
//        double cenaJaje = 20.60;
//        double cenaJabuke = 30.83;
//        double cenaSapuna = 80.20;

//        public void Provera()
//        {
//            Console.WriteLine("Koliko novca imate ");
//            double raspolozivaSredstva = Convert.ToInt32(Console.ReadLine());

//            if (raspolozivaSredstva <= cenaJaje)
//            {
//                // Kupac nema sredstava za kupovinu najmanje jednog artikla
//                Console.WriteLine("Nedovoljno sredstava na racunu");
//            }
//            else if (raspolozivaSredstva >= cenaJaje)
//            {
//                // Kupac ima sredstava za kupovinu najmanje jednog artikla
//                Console.WriteLine("Izaberite proivod koji zelite kupiti \n");
//                Console.WriteLine("1. Mleko, 2. Jaje, 3. Jabuke, 4. Sapun");

//                double odabraniArtikal = Convert.ToDouble(Console.ReadLine());

//                if (odabraniArtikal == 1)
//                {
//                    // Kupili ste mleko i potrosili ? novca
//                    raspolozivaSredstva -= cenaMleka;

//                    Console.WriteLine
//                        ("Kupili ste mleko " + "Preostalo vam je \n" + Math.Round(raspolozivaSredstva, 2) + " Dinara ");
//                }

//            }

//        }

//        public void Prodavnica()
//        {
//            Console.WriteLine("Koliko zelite mleka ? \n");
//            mleko = Convert.ToInt32(Console.ReadLine());

//            Console.WriteLine("Koliko zelite jaji? \n");
//            jaje = Convert.ToInt32(Console.ReadLine());

//            Console.WriteLine("Koliko zelite jabuka \n");
//            jabuke = Convert.ToInt32(Console.ReadLine());

//            Console.WriteLine("Koliko zelite sapuna \n");
//            sapun = Convert.ToInt32(Console.ReadLine());

//            // Math round number.
//            double ukupnaCena =
//                Math.Round(mleko * cenaMleka +
//                jaje * cenaJaje +
//                jabuke * cenaJabuke +
//                sapun * cenaSapuna, 2);

//            Console.WriteLine("Ukupno za placanje " + ukupnaCena);

//        }

//        /// <summary>
//        /// Obavezna metoda za pozivanje u console app
//        /// </summary>
//        /// <param name="args"></param>
//        public static void Main(string[] args)
//        {
//            MiniShop sh = new MiniShop();
//            sh.Provera();
//            sh.Prodavnica();
//        }
//    }
//}