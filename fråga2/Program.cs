using System;

namespace fråga2
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Ange ett heltal:");
                int Nummer = int.Parse(Console.ReadLine());
                if (Nummer > 0)
                {
                    Console.WriteLine("Skriv ett till nummer");
                }
                if (Nummer == 0)
                    break;
            }
        }
    }
}