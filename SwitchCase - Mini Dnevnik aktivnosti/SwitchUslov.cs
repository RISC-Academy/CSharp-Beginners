//using System;

//namespace SchoolProject.SwitchCase
//{
//    public class SwitchCase
//    {
//        string db_Ponedeljak = @"D:\database\AktivnostiPonedeljak.txt";
//        string db_Utorak = @"D:\database\AktivnostiUtorak.txt";
//        string db_Sreda = @"D:\database\AktivnostiSreda.txt";
//        string db_Cetvrtak = @"D:\database\AktivnostiCetvrtak.txt";
//        string db_Petak = @"D:\database\AktivnostiPetak.txt";
//        string db_Subota = @"D:\database\AktivnostiSubota.txt";
//        string db_Nedelja = @"D:\database\AktivnostiNedelja.txt";

//        public static void Main(string[] args)
//        {
//            SwitchCase sc = new SwitchCase();
//            sc.SwitchCasePrimer();
//        }

//        public void SwitchCasePrimer()
//        {
//            string database = "";

//            Console.WriteLine("Odaberite dan:");

//            Console.WriteLine("1. Ponedeljak");
//            Console.WriteLine("2. Utorak");
//            Console.WriteLine("3. Sreda");
//            Console.WriteLine("4. Cetvrtak");
//            Console.WriteLine("5. Petak");
//            Console.WriteLine("6. Subota");
//            Console.WriteLine("7. Nedelja");

//            int dan = Convert.ToInt32(Console.ReadLine());

//            switch (dan)
//            {
//                case 1:
//                    database = db_Ponedeljak;
//                    break;

//                case 2:
//                    database = db_Utorak;
//                    break;

//                case 3:
//                    database = db_Sreda;
//                    break;

//                case 4:
//                    database = db_Cetvrtak;
//                    break;

//                case 5:
//                    database = db_Petak;
//                    break;

//                case 6:
//                    database = db_Subota;
//                    break;

//                case 7:
//                    database = db_Nedelja;
//                    break;

//                default:
//                    Console.WriteLine("Nepostojeci dan.");
//                    return;
//            }

//            Console.WriteLine();
//            Console.WriteLine("1. Procitaj aktivnosti");
//            Console.WriteLine("2. Upisi aktivnost");

//            int izbor = Convert.ToInt32(Console.ReadLine());

//            if (izbor == 1)
//            {
//                if (File.Exists(database))
//                {
//                    Console.WriteLine();
//                    Console.WriteLine("===== AKTIVNOSTI =====");
//                    Console.WriteLine(File.ReadAllText(database));
//                }
//                else
//                {
//                    Console.Clear();
//                    Console.WriteLine("Fajl ne postoji.");
//                    SwitchCasePrimer();
//                }
//            }
//            else if (izbor == 2)
//            {
//                Console.WriteLine("Unesite novu aktivnost:");

//                string aktivnost = Console.ReadLine();

//                if (!string.IsNullOrWhiteSpace(aktivnost))
//                {
//                    File.AppendAllText(
//                        database,
//                        aktivnost + Environment.NewLine);

//                    Console.WriteLine("Aktivnost sacuvana.");
//                }
//                else
//                {
//                    Console.WriteLine("Niste uneli tekst.");
//                }
//            }
//            else
//            {
//                Console.WriteLine("Pogresan izbor.");
//            }
//        }
//    }
//}
