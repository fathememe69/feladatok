using Collections;
using System.Linq;

namespace Feladatok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* 1. Filmek hosszát tároló lista
 * - hozz létre egy filmek hosszát (percben) tároló listát az alábbi film hosszakkal:
 *      89, 125, 215, 102, 378, 101, 101, 86, 97, 187
 * - írd ki konzolra az összes filmhosszat a listából
 */

            List<int> Filmek = new List<int>() { 89, 125, 215, 102, 378, 101, 101, 86, 97, 187 };
            foreach (int Percek in Filmek)
            {
                Console.WriteLine(Percek);
            }


            //2. írd ki, hogy hány 'film' van a lsitában

            Console.WriteLine("\n");
            int counter = Filmek.Count;
            Console.WriteLine(counter);


            //3. írd ki, hogy van-e 101 hosszú film a listában


            Console.WriteLine(Filmek.Contains(101));

            //4. töröld ki a 101 hosszú filmet a listából és ezután írd ki újra a lista tartalmát és hogy jelenleg hány film van a listában
            Console.WriteLine("\n remove 101");
            Filmek.Remove(101);

            foreach (int Percek in Filmek)
            {
                Console.WriteLine(Percek);
            }

            Console.WriteLine("\n");
            int counter2 = Filmek.Count;
            Console.WriteLine(counter2);

            //5. illeszd be a 2. helyre a '123' számot

            Console.WriteLine("\n insert 123");




            Filmek.Insert(1, 123);

            foreach (int Percek in Filmek)
            {
                Console.WriteLine(Percek);
            }

            //6. keresd meg a '123' hosszú film indexét a listában és irasd ki a konzolra
            Console.WriteLine("\n indexof 123");
            int index123 = Filmek.IndexOf(123);
            Console.WriteLine(index123);


            //7. amit a 6-os feladatban kaptál indexet: töröld ki a számot ezen az indexen
            Console.WriteLine("\n remove 123");
            Filmek.Remove(123);



            //8. irasd ki a listában lévő elemeket

            foreach (int Percek in Filmek)
            {
                Console.WriteLine(Percek);
            }

            //9. fordítsd meg a listában lévő elemek sorrendjét és írasd ki a konzolra újra a lista elemeit

            Console.WriteLine("\n reverse");
            Filmek.Reverse();
            foreach (int Percek in Filmek)
            {
                Console.WriteLine(Percek);
            }

            //10. rendezd növekvő sorrendbe a lsta elemeit, és írd ki őkat a konzolra
            Console.WriteLine("\n növekvő");
            Filmek.Sort();
            foreach (int Percek in Filmek)
            {
                Console.WriteLine(Percek);
            }

            Director jackson = new Director() { Name = "Jackson" };
            Director kurosawa = new Director() { Name = "Kurosawa" };
            Director scott = new Director() { Name = "Scott" };

            Movie abc = new Movie() { Title = "abc", Length = 123, Directo = jackson };
            Movie abcd = new Movie() { Title = "abcd", Length = 230, Directo = jackson };
            Movie samurai = new Movie() { Title = "samurai", Length = 89, Directo = kurosawa };
            Movie alien = new Movie() { Title = "alien", Length = 117, Directo = scott };
            Movie runner = new Movie() { Title = "runner", Length = 117, Directo = scott };

            Console.WriteLine("\n");

            
            List<Movie> Movies = new List<Movie>();
            Movies.Add(abc);
            Movies.Add(abcd);
            Movies.Add(samurai);
            Movies.Add(alien);
            Movies.Add(runner);

            foreach (Movie movie in Movies)
            {
                Console.WriteLine($"{movie.Title}");
            }

            Console.WriteLine("\n");
            int count = Movies.Count;
            Console.WriteLine(count);

            Console.WriteLine(Movies.Contains(samurai));
            Console.WriteLine("\n remove samurai");
            Movies.Remove(samurai);

            foreach (Movie movie in Movies)
            {
                Console.WriteLine($"{movie.Title}");
            }

            Console.WriteLine("\n");

            Movie Minecraft = new Movie() { Title = "Minecraft", Length = 100, Directo = scott };

            counter = Movies.Count;

            Movies.Insert(counter, Minecraft);

            foreach (Movie movie in Movies)
            {
                Console.WriteLine($"{movie.Title}");
            }

            Console.WriteLine("\n");


            foreach (Movie movie in Movies)
            {
                Console.WriteLine($"{movie.Title}, {movie.Length}");
            }

            Console.WriteLine("\n");

            Movies.Find();

            foreach (Movie movie in Movies)
            {
                Console.WriteLine();
            }

            Console.WriteLine("\n");

            Movies.Find();

                foreach (Movie movie in Movies)
            {
                Console.WriteLine();
            }

            Movies.Find();

            counter = Movies.Count;


            Movies.Average();

            foreach (Movie movie in Movies)
            {
                
            }



            Console.WriteLine("\n");

            Console.WriteLine("\n");

            Console.WriteLine("\n");

            foreach (Movie movie in Movies)
            {
                Console.WriteLine($"{movie.Title}, {movie.Length}, {movie.Directo}");
            }
        }
    }
}
