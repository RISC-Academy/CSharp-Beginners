//using System;

//namespace SchoolProject.MiniKalkulator
//{
//    class Kalkulator
//    {
//        public int Sabiranje(int prviBroj, int drugiBroj)
//        {
//            return prviBroj + drugiBroj;
//        }

//        public int Oduzimanje(int prviBroj, int drugiBroj)
//        {
//            return prviBroj - drugiBroj;
//        }

//        public int Mnozenje(int prviBroj, int drugiBroj)
//        {
//            return prviBroj * drugiBroj;
//        }

//        public int Deljenje(int prviBroj, int drugiBroj)
//        {
//            return prviBroj / drugiBroj;
//        }

//        public static void Main(string[] args)
//        {
//            Kalkulator kalkulator = new Kalkulator();

//            Console.WriteLine("Unesite operaciju za računanje: + - * /");
//            string operacijaRacunanja = Console.ReadLine();

//            switch (operacijaRacunanja)
//            {
//                // Sabiranje
//                case "+":
//                    Console.Write("Unesi prvi broj: ");
//                    int s_prviBroj = Convert.ToInt32(Console.ReadLine());

//                    Console.Write("Unesi drugi broj: ");
//                    int s_drugiBroj = Convert.ToInt32(Console.ReadLine());

//                    Console.WriteLine(
//                        s_prviBroj + " + " + s_drugiBroj + " = " +
//                        kalkulator.Sabiranje(s_prviBroj, s_drugiBroj));

//                    break;

//                // Oduzimanje
//                case "-":
//                    Console.Write("Unesi prvi broj: ");
//                    int o_prviBroj = Convert.ToInt32(Console.ReadLine());

//                    Console.Write("Unesi drugi broj: ");
//                    int o_drugiBroj = Convert.ToInt32(Console.ReadLine());

//                    Console.WriteLine(
//                        o_prviBroj + " - " + o_drugiBroj + " = " +
//                        kalkulator.Oduzimanje(o_prviBroj, o_drugiBroj));

//                    break;

//                // Množenje
//                case "*":
//                    Console.Write("Unesi prvi broj: ");
//                    int m_prviBroj = Convert.ToInt32(Console.ReadLine());

//                    Console.Write("Unesi drugi broj: ");
//                    int m_drugiBroj = Convert.ToInt32(Console.ReadLine());

//                    Console.WriteLine(
//                        m_prviBroj + " * " + m_drugiBroj + " = " +
//                        kalkulator.Mnozenje(m_prviBroj, m_drugiBroj));

//                    break;

//                // Deljenje
//                case "/":
//                    Console.Write("Unesi prvi broj: ");
//                    int d_prviBroj = Convert.ToInt32(Console.ReadLine());

//                    Console.Write("Unesi drugi broj: ");
//                    int d_drugiBroj = Convert.ToInt32(Console.ReadLine());

//                    if (d_drugiBroj == 0)
//                    {
//                        Console.WriteLine("Nije moguće deliti sa nulom.");
//                    }
//                    else
//                    {
//                        Console.WriteLine(
//                            d_prviBroj + " / " + d_drugiBroj + " = " +
//                            kalkulator.Deljenje(d_prviBroj, d_drugiBroj));
//                    }

//                    break;

//                default:
//                    Console.WriteLine("Nepoznata operacija.");
//                    break;
//            }
//        }
//    }
//}