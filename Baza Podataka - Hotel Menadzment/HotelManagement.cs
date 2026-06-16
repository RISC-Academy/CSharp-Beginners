//using System;

//class HotelManagement
//{
//    string imeGosta;
//    string prezimeGosta;
//    int godiste;
//    string drzavaGosta;
//    string sacuvaniPodaci = @"D:\Guests.csv";

//    public static void Main(string[] args)
//    {
//        HotelManagement primer = new HotelManagement();
//        primer.Rezervacija();
//    }

//    public void Rezervacija()
//    {
//        Console.WriteLine("1. Dodaj gosta");
//        Console.WriteLine("2. Pregled na sve goste u hotelu");
//        Console.WriteLine("3. Izlaz");

//        int izbor = Convert.ToInt32(Console.ReadLine());

//        switch (izbor)
//        {
//            case 1:
//                AddGuest();
//                break;
//            case 2:
//                // Pregledaj sve goste
//                Console.WriteLine(File.ReadAllText(sacuvaniPodaci));
//                    break;
//            case 3:
//                Console.WriteLine("Dovidjenja!");
//                break;

//            default:
//                Console.WriteLine("Nepostojeca opcija.");
//                break;
//        }
//    }

//    public void AddGuest()
//    {
//        Console.WriteLine("Unesite ime gosta:");
//        imeGosta = Console.ReadLine();

//        Console.WriteLine("Unesite prezime gosta:");
//        prezimeGosta = Console.ReadLine();

//        Console.WriteLine("Unesite godinu rodjenja gosta:");
//        godiste = Convert.ToInt32(Console.ReadLine());

//        Console.WriteLine("Unesite drzavu porekla gosta");
//        drzavaGosta = Console.ReadLine();

//        if (!File.Exists(sacuvaniPodaci))
//        {
//            File.WriteAllText(sacuvaniPodaci, "\n" +
//                "Ime : Prezime : Godiste : Drzava\n");
//        }

//        File.AppendAllText(sacuvaniPodaci,
//            imeGosta + " " +
//            prezimeGosta + " " +
//            godiste + " " + 
//            drzavaGosta + "\n");

//        Console.WriteLine("Gost uspesno dodat u lokalnoj bazi podataka " +
//            sacuvaniPodaci);
//    }
//}






