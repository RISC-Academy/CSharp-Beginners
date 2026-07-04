//using System;

//namespace SchoolProject.SwitchCaseUslov
//{
//    class DnevneAktivnosti
//    {
//        string baza_podataka = @"D:\bazapodataka\ponedeljak.txt";

//        public static void Main(string[] args)
//        {
//            DnevneAktivnosti dnevnik = new DnevneAktivnosti();

//            Console.WriteLine("Odaberite dan u nedelji");
//            Console.WriteLine("1. Ponedeljak, 2. Utorak, 3. Sreda, 4. Cetvrtak, 5. Petak, 6. Subota, 7. Nedelja");

//            int izbor = Convert.ToInt32(Console.ReadLine());

//            switch (izbor)
//            {
//                case 1:
//                    // Dnevne aktivnosti za ponedeljak
//                    // Unesi zeljeni tekst za dnevne aktivnosti - Ponedeljak
//                    Console.Write("1. Napisite vase aktivnosti za ponedeljak : ");
//                    Console.Write("2. Procitajte vase aktivnosti za ponedeljak : ");
//                    int unos = Convert.ToInt32(Console.ReadLine());

//                    if (unos == 1)
//                    {
//                        Console.Write("Napisite aktivnosti za ponedeljak : ");
//                        string unosTeksta = Console.ReadLine();
//                        File.AppendAllText(dnevnik.baza_podataka, unosTeksta);

//                    } else if (unos == 2) {

//                        Console.WriteLine(File.ReadAllText(dnevnik.baza_podataka));
//                    }
//                        break;

//            }

//        }

//    }
//}