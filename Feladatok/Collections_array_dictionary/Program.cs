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
            









        }
    }
}
