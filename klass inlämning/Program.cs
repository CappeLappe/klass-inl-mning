using System;

namespace klass_inlämning
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                Main1 gym = new Main1();
                Console.WriteLine("1. gymkort");
                Console.WriteLine("2. Busskort");
                Console.WriteLine("3. mobilabodemang");
                Console.WriteLine("4. Skolskåp");
                int choice = Int32.Parse(Console.ReadLine());
                if (choice == 1)
                {
                    gym.Gym();
                }
                else if (choice == 2)
                {
                    Console.WriteLine("You did not choose 1");

                }
                else if (choice == 3)
                {
                    Console.WriteLine("You chose 3");
                }
                else if (choice == 4)
                {
                    Console.WriteLine("You chose 4");
                }
            }
        }
    }
}