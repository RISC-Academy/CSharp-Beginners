//using System;

//namespace Vezbe_OOP
//{
//    // Primer definisanja konstruktora
//    class Student
//    {
//        public string Ime;
//        public string Prezime;
//        public int Godine;
//        public double Prosek;

//        // Konstruktor
//        public Student(string ime, string prezime, int godine, double prosek)
//        {
//            Ime = ime;
//            Prezime = prezime;
//            Godine = godine;
//            Prosek = prosek;
//        }

//        public static void Main(string[] args)
//        {
//            // Primer kreiranja objekta klase Student
//            Student prviStudent = new Student("Demir", "Nezirovic", 32, 8.0);
//            Student drugiStudent = new Student("Amin", "Skrijelj", 20, 10.0);

//            Console.WriteLine($"Prvi student: {prviStudent.Ime} {prviStudent.Prezime}, Godine: {prviStudent.Godine}, Prosek: {prviStudent.Prosek}" + "\n");

//            Console.Write("--------------------------------------------------------" + "\n");

//            Console.WriteLine($"Prvi student: {drugiStudent.Ime} {drugiStudent.Prezime}, Godine: {drugiStudent.Godine}, Prosek: {drugiStudent.Prosek}" + "\n");
//        }
//    }

//}