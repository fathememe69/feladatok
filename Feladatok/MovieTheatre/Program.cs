namespace MovieTheatre

{

    internal class Program

    {

        static void Main(string[] args)

        {

            Movie action1 = new Movie("Action1", 110, 2026);

            Movie action2 = new Movie("Action2", 139, 2026);

            Movie comedy1 = new Movie("Comedy1", 123, 2025);

            Movie comedy2 = new Movie("Comedy2", 98, 1994);

            Movie historicall = new Movie("Historicall 1", 76, 2000);

            Cinema puskas = new Cinema("Puskas", 4);

            puskas.AddMovie(action1);

            puskas.AddMovie(action2);

            puskas.AddMovie(comedy1);

            puskas.AddMovie(comedy2);
            puskas.AddMovie(historicall);

            Console.WriteLine(puskas.Movies.Count);

            Console.WriteLine($"\n");

            Console.WriteLine(puskas.Movies.Contains(action1));

            Console.WriteLine($"\n");

            Console.WriteLine(puskas.Movies[2].Title);

            Console.WriteLine($"\n");

            Movie comedy3 = new Movie("Comedy 3", 100, 1993);

            puskas.Movies.Insert(2, comedy3);

            Console.WriteLine($"\n");

            Console.WriteLine(puskas.Movies[2].Title);
            Console.WriteLine(puskas.Movies[3].Title);

            Console.WriteLine($"\n");

            int leghosszabbfilm = puskas.Movies.Max(x => x.Length);

            Console.WriteLine(leghosszabbfilm);



            int hossz = puskas.Movies[0].Length;
            Movie leghosszannFilm = puskas.Movies[0];
            
            foreach (Movie movie in puskas.Movies)
            {
                if(hossz < movie.Length)
                {
                    hossz = movie.Length;
                    leghosszannFilm = movie;
                }
            }
            Console.WriteLine(hossz);
            Console.WriteLine(leghosszannFilm.Title);
           int index = puskas.Movies.IndexOf(leghosszannFilm);
            Console.WriteLine(index);


            Console.WriteLine($"\n");

            puskas.InitEmptyCinema();

            puskas.Screenings[1].Add(action1);

            puskas.Screenings[1].Add(action2);

            puskas.Screenings[2].Add(comedy1);

            puskas.Screenings[2].Add(comedy2);

            puskas.Screenings[3].Add(historicall);

            int dictionarycount = puskas.Screenings.Count;

            Console.WriteLine(dictionarycount);

            foreach (KeyValuePair<int, List<Movie>> kvp in puskas.Screenings)

            {

                int room = kvp.Key;

                Console.WriteLine($"Kulcs - terem: {room}");

                List<Movie> list = kvp.Value;

                foreach (Movie movie in list)

                {

                    Console.WriteLine($"Érték - filmek: {movie.Title}");

                }

            }

            Console.WriteLine($"Van 2-es kulcs a dictionaryben?: {puskas.Screenings.ContainsKey(2)}");

            if (puskas.Screenings.ContainsKey(2) == true)

            {

                foreach (KeyValuePair<int, List<Movie>> kvp in puskas.Screenings)

                {

                    List<Movie> list = kvp.Value;

                    foreach (Movie movie in list)

                    {

                        if (kvp.Key == 2)

                        {

                            Console.WriteLine($"2-es teremben vetített filmek: {movie.Title}");

                        }

                    }

                }

            }

            puskas.ExistingRoom(1);

            Console.WriteLine("\nVan-e 6-os terem?");

            puskas.ExistingRoom(6);

            int longest = puskas.Movies.Max(x => x.Length);

            foreach (KeyValuePair<int, List<Movie>> kvp in puskas.Screenings)

            {

                List<Movie> list = kvp.Value;

                foreach (Movie movie in list)

                {

                    if (longest == movie.Length)

                    {

                        Console.WriteLine($"2-es teremben vetített filmek: {movie.Title}");

                    }

                }

            }

        }

    }

}



