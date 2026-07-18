//using System;

//namespace SchoolProject.OOP___Vezbe.IgraBrojZivota
//{
//    public class IgraBrojZivota
//    {
//        public int brojZivota = 3;

//        public static void Main(string[] args)
//        {
//            int randomBroj = Random.Shared.Next(1, 20);
//            Console.WriteLine("Pogodi broj od 1 - 20");

//            IgraBrojZivota igra = new IgraBrojZivota();

//            int unosKorisnika;

//            do
//            {
//                unosKorisnika = Convert.ToInt32(Console.ReadLine());
//                if (unosKorisnika != randomBroj)
//                {
//                    igra.brojZivota--;
//                    Console.WriteLine("Imate jos " + igra.brojZivota + "Zivota");
//                }
//                else
//                {
//                    // Pogodili ste tacan broj
//                    Console.WriteLine("Pogodili ste tacan broj");
//                }

//            }  while (igra.brojZivota != 0 && unosKorisnika != randomBroj);
//            Console.WriteLine("Game Over");
//        }
//    }
//}
