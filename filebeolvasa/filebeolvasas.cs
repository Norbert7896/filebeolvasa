using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace fajlkezeles2
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string[]> megrendekok = new List<string[]>();
            FileStream fs = new FileStream("../../megrendelo.txt", FileMode.Open, FileAccess.Read);
            StreamReader sr = new StreamReader(fs, Encoding.UTF8);
            string oszlopnev = sr.ReadLine();
            while (!sr.EndOfStream)
            {
                megrendekok.Add(sr.ReadLine().Split(';'));
            }
            Console.WriteLine(oszlopnev);
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(megrendekok[i][1]);
            }
            /*   int cv = 0;
               while (cv < 10)
               {
                   Console.WriteLine(megrendekok[cv][1]);
                   cv++;
               }*/
            // Hány megrendelő regisztrált szegedről?
            int szegedDB = 0;
            for (int i = 0; i < megrendekok.Count; i++)
            {
                if (megrendekok[i][2] == "Szeged")
                    szegedDB++;
            }
            Console.WriteLine($"A nyílvántartásunkban {szegedDB} megrendelő van Szegedről.");
            //Madarász István szerepel e a nyilvántarrásban?
            Console.Write("Kérek egy nevet: ");
            string nev = Console.ReadLine();

            /*int z = 0;
                while(z<megrendekok.Count && megrendekok[z][1]!="Madarász István") z++;
            if (z < megrendekok.Count)
                Console.WriteLine("Van Madarász István a megrendelők között");
            else
                Console.WriteLine("Nincs ilyen megrendelő");
            Console.ReadKey();*/
            //Listába gyűjte ki a budapesti megrendelőket és ezután lista szerint írassa ki!!
            int budapestDB = 0;
            for (int i = 0; i < megrendekok.Count; i++)
            {
                if (megrendekok[i][2] == "Budapest")
                    budapestDB++;
            }

        }
    }
}
