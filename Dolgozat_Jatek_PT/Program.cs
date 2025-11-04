using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Dolgozat_Jatek_PT
{

    static class Program
    {
        static List<Jatek> jatekadat = new List<Jatek>();
        static void Main(string[] args)
        {
            Adatbeolvas();

            //1 feladat
            Console.WriteLine("\n1. feladat: ");

            var joJatek = jatekadat.Where(x => x.ertekeles >= 9);
            foreach (var item in joJatek)
            {
                Console.WriteLine($"{item.nev} {item.tipus} {item.platform} {item.kiev} {item.ertekeles}");
            }
            

            //2 feladat
            Console.WriteLine("\n2. feladat: ");
            var Nintendo = jatekadat.Where(x => x.platform.Contains("Nintendo") && x.kiev > 2015 && x.ertekeles >= 8);
            foreach (var item in Nintendo)
            {
                Console.WriteLine($"{item.nev} {item.tipus} {item.platform} {item.kiev} {item.ertekeles}");
            }

            //3 feladat
            Console.WriteLine("\n3. feladat: ");
            var kievSzerint = jatekadat.OrderByDescending(x=>x.kiev);
            foreach (var item in kievSzerint)
            {
                Console.WriteLine($"{item.nev} {item.tipus} {item.platform} {item.kiev} {item.ertekeles}");
            }

            //4 feladat
            Console.WriteLine("\n4. feladat: ");
            var legmagasabbTiz = jatekadat.OrderByDescending(x=>x.ertekeles).Take(10);
            foreach (var item in legmagasabbTiz)
            {
                Console.WriteLine($"{item.nev} {item.ertekeles}");
            }

            //5 feladat(?)
            //Console.WriteLine("\n5. feladat: ");
            //var platformSzerint = jatekadat.GroupBy(x => x.platform).Select(y => new { nev = y.Key, db = y.Count() });
            //Console.WriteLine();


            //6 feladat(?)
            //Console.WriteLine("\n6. feladat: ");
            //var tipusSzerint = jatekadat.GroupBy(x => x.tipus).Count();
            //foreach (var item in tipusSzerint)
            //{
            //Console.WriteLine($"Legtöbb: {item}");
            //}

            //7 feladat
            Console.WriteLine("\n7. feladat: ");
            var atlagFelh = jatekadat.Select(x=>x.ertekeles).Average();
            Console.WriteLine("Átlag felhasznló értékelése: " + atlagFelh);

            //8 feladat(?)
            Console.WriteLine("\n8.  feladat: ");
            var legmagasabbAtlag = jatekadat.Select(x=>x).GroupBy(x=>x.platform).OrderBy(z=>z.Average(d=>d.ertekeles)).ToList();
            Console.WriteLine(legmagasabbAtlag);

            //9 feladat
            Console.WriteLine("\n9. feladat: ");
            var legkissebbErtek = jatekadat.Select(x=>x).OrderBy(x=>x.ertekeles).ToList().Take(1);
            foreach (var item in legkissebbErtek)
            {
                Console.WriteLine($"{item.nev} Legkissebb: {item.ertekeles}");
            }

            var legmagasabbErtek = jatekadat.Select(x => x).OrderByDescending(x => x.ertekeles).ToList().Take(1);
            foreach (var item in legmagasabbErtek)
            {
                Console.WriteLine($"{item.nev} Legmagasabb: {item.ertekeles}");
            }

            //10 feladat
            Console.WriteLine($"\n10.feladat: ");
            var jatekTipus = jatekadat.Select(x=>x.tipus).Distinct().ToList();
            foreach (var item in jatekTipus)
            {
                Console.WriteLine($"{item}");
            }

            //11 feladat

            //var nevKiev = jatekadat.Select()

            //12 feladat

            //Console.WriteLine("\n 12. feladat: ");
            //var actionLista = jatekadat.Select(x=>x).GroupBy(x=>x.tipus.Contains("Action")).OrderBy(y=>y).ToList();

            //14 feladat
            Console.WriteLine($"\n14. feladat: ");
            var nevPlatform = jatekadat.Where(x => x.kiev < 2005).ToList();
            foreach (var item in nevPlatform)
            {
                Console.WriteLine($"{item.nev} {item.platform}");
            }



            //16

            var tipusonkentPlatform = jatekadat.GroupBy(x=>x.tipus).Select(y=> new {tipusNev = y.Key, platformok = y.Select(z=>z.platform).Distinct().ToList()});

            foreach (var item in tipusonkentPlatform)
            {
                Console.WriteLine($"{item.tipusNev}");
                foreach (var elem in item.platformok)
                {
                    Console.WriteLine($"{elem}");
                }
            }


            Console.ReadKey();
        }

         public static void Adatbeolvas()
        {
            using (StreamReader olvas = new StreamReader("games_dataset.csv"))
            {
                olvas.ReadLine();
                while (!olvas.EndOfStream)
                {
                    string[] sor = olvas.ReadLine().Split(';');
                    var egyAdat = new Jatek (sor[0], sor[1],sor[2],int.Parse(sor[3]),double.Parse(sor[4]));
                    jatekadat.Add(egyAdat);
                }
                //Console.WriteLine("File beolvasás kész");
            }
        }
    }
}
