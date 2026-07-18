//using System;

//namespace SchoolProject.OOP_Vezbe.Polimorfizam
//{
//    /// <summary>
//    /// Primer definicije polimorfizma u C#
//    /// keyword : Virtual 
//    /// base klasa je - Sport
//    /// </summary>
//    public class Sport
//    {
//        public virtual void Igraj()
//        {
//            Console.Write("Igraj sport");
//        }
//    }

//    public class Fudbal : Sport
//    {

//        public override void Igraj()
//        {
//            Console.Write("Igraj fudbal \n");
//        }
//    }

//    public class Kosarka : Sport
//    {
//        public override void Igraj()
//        {
//            Console.Write("Igraj kosarku \n");
//        }
//    }

//    class ConsoleRun
//    {
//        public static void Main(string[] args)
//        {
//            Sport fudbal = new Fudbal();
//            Sport kosarka = new Kosarka();

//            fudbal.Igraj();
//            kosarka.Igraj();

//        }
//    }
//}
