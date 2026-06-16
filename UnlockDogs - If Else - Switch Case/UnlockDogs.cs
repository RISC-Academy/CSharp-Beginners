//namespace SchoolProject.OslobodiPse
//{
//    class OtkljucajKavez
//    {
//        public int spaseniPsi = 0;

//        public static void Main(string[] args)
//        {
//            OtkljucajKavez ok = new OtkljucajKavez();
//            ok.SpasiPse();
//        }

//        public void SpasiPse()
//        {
//            int psi = 1;

//            while (psi <= 5)
//            {
//                switch (psi)
//                {
//                    case 1:
//                        Console.WriteLine("5 stenaca je zarobljeno, da otkljucate prvog keycode je 6 + 4 ");
//                        if (Convert.ToInt32(Console.ReadLine()) == 10)
//                        {
//                            Console.WriteLine("Spasili ste prvog psa");
//                            psi++;
//                        }
//                        else
//                        {
//                            Console.WriteLine("Wrong key");
//                        }
//                        break;

//                    case 2:
//                        Console.WriteLine("da otkljucate drugog keycode je 15 - 7 ");

//                        if (Convert.ToInt32(Console.ReadLine()) == 8)
//                        {
//                            Console.WriteLine("Spasili ste drugog psa");
//                            psi++;
//                        }
//                        else
//                        {
//                            Console.WriteLine("Wrong key");
//                        }
//                        break;

//                    case 3:
//                        Console.WriteLine("da otkljucate treceg keycode je 3 * 5 ");

//                        if (Convert.ToInt32(Console.ReadLine()) == 15)
//                        {
//                            Console.WriteLine("Spasili ste treceg psa");
//                            psi++;
//                        }
//                        else
//                        {
//                            Console.WriteLine("Wrong key");
//                        }
//                        break;

//                    case 4:
//                        Console.WriteLine("da otkljucate cetvrtog keycode je 36 / 6 ");

//                        if (Convert.ToInt32(Console.ReadLine()) == 6)
//                        {
//                            Console.WriteLine("Spasili ste prvog psa");
//                            psi++;
//                        }
//                        else
//                        {
//                            Console.WriteLine("Wrong key");
//                        }
//                        break;

//                    case 5:
//                        Console.WriteLine("da otkljucate petog keycode je 8 + 2 * 4");

//                        if (Convert.ToInt32(Console.ReadLine()) == 16)
//                        {
//                            Console.WriteLine("Spasili ste prvog psa");
//                            psi++;
//                        }
//                        else
//                        {
//                            Console.WriteLine("Wrong key");
//                        }
//                        break;
//                }
//            }
//        }
//    }
//}