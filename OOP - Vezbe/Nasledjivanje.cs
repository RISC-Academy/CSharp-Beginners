//using System;

//namespace Vezbe_OOP
//{
//    // Primer nasledjivanja klase
//    public class Zaposleni
//    {
//        public string ime;
//        public string prezime;

//        public double plata;

//        public void PrikaziPodatke()
//        {
//            Menadzer menadzer = new Menadzer();
//            Programer programer = new Programer();

//            menadzer.ime = "Brian";
//            menadzer.prezime = "Shuster";

//            menadzer.plata = 17000;

//            programer.ime = "Demir";
//            programer.prezime = "Nezirovic";

//            programer.plata = 4000;

//            menadzer.odeljenje = "CEO";
//            programer.jezikProgramiranje = "C#";

//            Console.WriteLine
//                ("Menadzer: " + menadzer.ime + " " + menadzer.prezime 
//                + " - Plata: " + menadzer.plata + " - Odeljenje: " 
//                + menadzer.odeljenje);
//        }

//        public static void Main(string[] args)
//        {
//            Zaposleni zaposleni = new Zaposleni();
//            zaposleni.PrikaziPodatke();

//        }
//    }

//    // Menadzer nasledjuje sve iz klase Zaposleni
//    public class Menadzer : Zaposleni
//    {
//        public string odeljenje;
//    }

//    // Programer nasledjuje sve iz klase Zaposleni
//    public class Programer : Zaposleni
//    {
//        public string jezikProgramiranje;
//    }
//}
