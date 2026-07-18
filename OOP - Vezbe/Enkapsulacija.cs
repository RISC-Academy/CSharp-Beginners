//using System;
//using System.Collections.Generic; // Za rad sa listama <>

//namespace SchoolProject.OOP_Vezbe.Enkapsulacija
//{
//    public class BankovniRacun
//    {
//        private double stanje;

//        void Uplati(double iznos)
//        {
//            stanje += iznos;
//        }

//        bool Isplati(double iznos)
//        {
//            if (stanje > iznos)
//            {
//                // Moze da se isplati novac
//                stanje -= iznos;
//            }
//            else
//            {
//                Console.WriteLine("Nemate dovoljno novca na racunu");
//            }
//            return true;
//        }

//        double VratiStanje()
//        {
//            Console.WriteLine("Imate na racunu " + stanje);
//            return stanje;
//        }

//        public void Racun()
//        {
//            Console.WriteLine("1. Uplati, 2. Isplati, 3. Pregledaj stanje");

//            int izbor = Convert.ToInt32(Console.ReadLine());

//            switch (izbor)
//            {
//                case 1:
//                    Console.WriteLine("Unesite iznos za uplatu: ");
//                    Uplati(Convert.ToDouble(Console.ReadLine()));
//                    break;
//                case 2:
//                    Console.WriteLine("Unesite iznos za isplatu: ");
//                    Isplati(Convert.ToDouble(Console.ReadLine()));
//                    break;
//                case 3:
//                    Console.WriteLine("Pregledaj stanje");
//                    break;
//                default:
//                    Console.WriteLine("Nepoznata opcija");
//                    break;
//            }

//            VratiStanje();
//            Racun();
//        }

//        public static void Main(string[] args)
//        {
//            BankovniRacun racun = new BankovniRacun();

//            racun.Racun();
//        }
//    }
//}

