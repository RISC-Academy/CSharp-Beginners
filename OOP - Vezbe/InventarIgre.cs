//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace SchoolProject.OOP___Vezbe.InventarIgre
//{
//    public class Predmet
//    {
//        public string naziv;
//        public string tip;

//        public int vrednost;

//        List<Predmet> predmet = new List<Predmet>();

//        public void Inventar()
//        {

//            Console.WriteLine("1. Dodaj predmet, 2. Prikazi inventar, 3. Izlaz");
//            int unos = Convert.ToInt32(Console.ReadLine());

//            switch (unos)
//            {
//                case 1:
//                    Predmet noviPredmet = new Predmet();

//                    Console.WriteLine("Unesi Naziv predmeta");
//                    noviPredmet.naziv = Convert.ToString(Console.ReadLine());

//                    Console.WriteLine("Unesi Tip predmeta");
//                    noviPredmet.tip = Convert.ToString(Console.ReadLine());

//                    Console.WriteLine("Unesi Vrednost predmeta");
//                    noviPredmet.vrednost = Convert.ToInt32(Console.ReadLine());

//                    predmet.Add(noviPredmet);

//                    Inventar();

//                    break;
//                case 2:
//                    foreach (Predmet p in predmet)
//                    {
//                        Console.WriteLine(p.naziv + "(" + "Tip" + p.tip + "," + p.vrednost + ")");
//                    }
//                    Inventar();
//                    break;
//                case 3:
//                    Environment.Exit(0);
//                    break;

//                default:
//                    Console.WriteLine("Ne postoji unos");
//                    break;
//            }
//        }

//        public static void Main(string[] args)
//        {
//            Predmet predmet = new Predmet();

//            predmet.Inventar();
//        }
//    }
//}