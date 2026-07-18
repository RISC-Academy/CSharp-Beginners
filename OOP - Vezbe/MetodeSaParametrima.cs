//using System;

//namespace SchoolProject.OOPVezbe.MetodeIParametri
//{
//    public class Kalkulator
//    {
//        double Saberi(double a, double b)
//        {
//            return a + b;
//        }

//        double Oduzmi(double a, double b)
//        {
//            return a - b;
//        }

//        double Pomnozi(double a, double b)
//        {
//            return a * b;
//        }

//        double Podeli(double a, double b)
//        {
//            // Ne mozemo deliti sa 0
//            if (b == 0)
//            {
//                Console.WriteLine("Nije moguce mnozenje sa nulom");
//                return 0;
//            }

//            return a / b;

//        }

//        public static void Main(string[] args)
//        {
//            // 
//            Console.WriteLine("Unesi prvi broj ");
//            double prviBroj = Convert.ToDouble(Console.ReadLine());

//            Console.WriteLine("Unesi drugi broj ");
//            double drugiBroj = Convert.ToDouble(Console.ReadLine());

//            Kalkulator kalkulator = new Kalkulator();
            
//            Console.WriteLine("Sabiranje " + kalkulator.Saberi(prviBroj, drugiBroj));
//            Console.WriteLine("Oduzimanje " + kalkulator.Oduzmi(prviBroj, drugiBroj));
//            Console.WriteLine("Mnozenje " + kalkulator.Pomnozi(prviBroj, drugiBroj));
//            Console.WriteLine("Deljenje " + kalkulator.Podeli(prviBroj, drugiBroj));

//        }
//    }
//}
