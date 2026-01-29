using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomolyaN_almaoop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Gyumolcs korte = new Gyumolcs("Körte", "Zöld", 150);
            Alma jonatan = new Alma("Alma", "Piros", 200, "Jonatán");

            Console.WriteLine(korte);
            Console.WriteLine(jonatan);

            List<Gyumolcs> gyumolcsok = new List<Gyumolcs>();
            gyumolcsok.Add(new Gyumolcs("Narancs", "Narancssárga", 200));
            gyumolcsok.Add(new Gyumolcs("Banán", "Sárga", 120));
            gyumolcsok.Add(new Alma("Alma", "Piros", 210, "Fuji"));
            gyumolcsok.Add(new Gyumolcs("Körte", "Zöld", 160));
            gyumolcsok.Add(new Alma("Alma", "Piros", 180, "Idared"));
            gyumolcsok.Add(new Alma("Alma", "Zöld", 200, "Granny Smith"));
            gyumolcsok.Add(new Gyumolcs("Szőlő", "Lila", 300));
            gyumolcsok.Add(new Gyumolcs("Eper", "Piros", 50));
            gyumolcsok.Add(new Alma("Alma", "Sárga", 170, "Golden Delicious"));
            gyumolcsok.Add(new Alma("Alma", "Piros", 190, "Gala"));

            int almaCount = 0;
            int nemAlmaCount = 0;

            foreach (var gyumolcs in gyumolcsok)
            {
                if (gyumolcs is Alma)
                {
                    almaCount++;
                }
                else
                {
                    nemAlmaCount++;
                }
            }

            Console.WriteLine($"\nAlmák száma a listában: {almaCount}");
            Console.WriteLine($"Nem almák száma a listában: {nemAlmaCount}");

            Console.ReadKey();
        }
    }
}