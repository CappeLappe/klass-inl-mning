using System;

namespace klass_inlämning
{
    public class Main1
    {
        public void Gym()
        {
            Program main = new Program();
            Gymkort kort1 = new Gymkort();
            kort1.name = "Casper";
            kort1.kortnummer = 1;
            kort1.saldo = 1000;

            kort1.PrintInfo();
            kort1.Ceckin();
            kort1.AddSaldo(200);
            kort1.PrintInfo();
        }
        
    }
    public class Gymkort
    {
        public string name;
        public int kortnummer;
        public double saldo;

        public void PrintInfo()
        {
            {
                int choice;
                do
                {
                    Program main = new Program();
                    Console.WriteLine("Namn: " + name);
                    Console.WriteLine("Kortnummer: " + kortnummer);
                    Console.WriteLine("Saldo: " + saldo + " kr");
                    Console.WriteLine("-------------------------");
                    Console.WriteLine("Vad vill du göra");
                    Console.WriteLine("1. checka in");
                    Console.WriteLine("2. lägga till saldo");
                    Console.WriteLine("3. se saldo");
                    Console.WriteLine("4. logga ut");
                    choice = Int32.Parse(Console.ReadLine());
                    if (choice == 1)
                    {
                        Ceckin();
                    }
                    else if (choice == 2)
                    {
                        Console.WriteLine("Hur mycket vill du lägga till?");
                        double amount = Double.Parse(Console.ReadLine());
                        AddSaldo(amount);
                    }
                    else if (choice == 3)
                    {
                        Console.WriteLine("Ditt saldo är: " + saldo + " kr");
                    }
                } while (choice != 4);
            }
        }
            
        
        public void Ceckin()
        {
            Console.WriteLine(name + " har checkat in på gymmet.");
            PrintInfo();
        }
        public void AddSaldo(double amount)
        {
            saldo += amount;
            Console.WriteLine(amount + " kr har lagts till på ditt gymkort.");
            PrintInfo();
        }
    }   
}
