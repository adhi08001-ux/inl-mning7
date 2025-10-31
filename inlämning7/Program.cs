using System;

class Program
{
    static void Main(string[] args)
    {
        int a;

        while (true)
        {
            Console.Write("Mata in ett positivt a (eller ett negativt för att avsluta): ");
            a = int.Parse(Console.ReadLine());

            if (a < 0)
            {
                Console.WriteLine("Du skrev in ett negativt a. Programmet avslutas.");
                break; 
            }
        }
    }
}