using System.Linq;

namespace Collections_array_dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] dailyVisitors = { 120, 180, 150, 240, 300 };

            for (int i = 0; i < dailyVisitors.Length; i++)
            {
                Console.WriteLine(dailyVisitors[i]);
            }

            int counter = dailyVisitors.Count();
            int sum = 0;
            foreach (int i in dailyVisitors)
            {
               sum += i;
            }
            Console.WriteLine($"Összes: {sum}");

            Console.WriteLine("Átlag: ");
            int average = (int)dailyVisitors.Average();
           
            Console.WriteLine(average);

            Dinosaur[] dinok = new Dinosaur[6];
            dinok[0] = new Dinosaur("Rex", 12, 8000, true);
            dinok[1] = new Dinosaur("Blue", 5, 150, true);
            dinok[2] = new Dinosaur("Leafy", 20, 6000, false);
            dinok[3] = new Dinosaur("Spike", 15, 4000, false);
            dinok[4] = new Dinosaur("Tiny", 2, 3, true);
            dinok[5] = new Dinosaur("Thunder", 30, 25000, false);

            Console.WriteLine($"\nElemszám: {dinok.Length} ");
            Console.WriteLine($"\nElső: {dinok[0].Name} ");
            Console.WriteLine($"\nUtolsó: {dinok[dinok.Length - 1].Name} ");

            int husevoCount = 0;

            for (int i = 0; i < dinok.Length; i++)
            {
                if ( dinok[i].IsCarnivore )
                {
                    husevoCount++;
                }
            }
            Console.WriteLine(husevoCount);

            Console.WriteLine("\n");
            Console.WriteLine("1000kg-nál nehezebb dínók: ");

            for (int i = 0; i < dinok.Length; i++)
            {
                if (dinok[i].Weight > 1000)
                {
                    Console.WriteLine(dinok[i].Name); 
                }
            }

            Console.WriteLine("\n");

            Dinosaur legnehezebb = dinok[0];

            for (int i = 0; i< dinok.Length; i++)
            {
                if (dinok[i].Weight > legnehezebb.Weight)
                {
                    legnehezebb = dinok [i];
                }
            }
            Console.WriteLine($"{legnehezebb.Name}, {legnehezebb.Weight}");

            List <Dinosaur> dinosaurs = new List <Dinosaur>();

            Console.WriteLine("\n");

            Dictionary<int, int> visitorCount = new Dictionary<int, int>()
            {
                [101] = 350,
                [102] = 420,
                [103] = 280,
                [104] = 510,
                [105] = 650,
            };

            foreach (KeyValuePair<int, int> visitorkvp in visitorCount)
            {
                int kulcs3 = visitorkvp.Key;
                int ertek = visitorkvp.Value;

                Console.WriteLine($"Helyazonositó: {kulcs3}, Látogatók: {ertek}");
            }
            Console.WriteLine("\n");

            Console.WriteLine(visitorCount[103]);

            Console.WriteLine("\n");

            
                if (!visitorCount.ContainsKey(106))
                {
                    Console.WriteLine("106-os kulcs nem létezik");
                   
                }
                else
                {
                    Console.WriteLine("létezik 106-os kulcs");
                }
                
            
            
            Console.WriteLine("\n");

            visitorCount[106] = 500;

            visitorCount[102] += 100;

            visitorCount.Remove(103);


            Console.WriteLine("\n");

           
            int sum2 = 0;

            foreach (KeyValuePair<int, int> visitorkvp in visitorCount)
            {
                sum2 += visitorkvp.Value;
            }
            Console.WriteLine($"Összes: {sum2}");

            int legtobbLatogato = visitorCount[101];
            int kulcs = 101;
            foreach (KeyValuePair<int, int> visitorkvp in visitorCount)
            {
                if (visitorkvp.Value > legtobbLatogato)
                {
                    legtobbLatogato = visitorkvp.Value;
                    kulcs = visitorkvp.Key;
                }
            }
            Console.WriteLine($" Legnagyobb látogatószámú hely kulcsa {kulcs},  Legnagyobb látogatószámú hely: {legtobbLatogato} ");

                Console.WriteLine("\n");

            Dictionary<int, double> ticketPrices = new Dictionary<int, double>()
            {
                [1] = 25.0,
                [2] = 15.0,
                [3] = 18.5,
                [4] = 65.0
            };

            foreach (KeyValuePair<int, double> ticketkvp in ticketPrices)
            {
                int kulcs2 = ticketkvp.Key;
                double ertek = ticketkvp.Value;

                Console.WriteLine($"Jegyazonosító: {kulcs}, Ár: {ertek}");
            }
            Console.WriteLine("\n");


            Console.WriteLine(ticketPrices.Values.Max());
     



        }
    }
}
