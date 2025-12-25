
using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter the two whole numbers");
            int n1 = int.Parse(Console.ReadLine());
            int n2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Select from below options:" +
            "1. Addition" +
            "2. Subtraction" +
            "3. Multiplication" +
            "4. Division");
            int opt = int.Parse(Console.ReadLine());

            if (opt == 1 || opt == 2 || opt == 3 || opt == 4)
            {
                Calculator obj = new Calculator(n1, n2, opt);
            }
            else
            {
                Console.WriteLine("You have entered wrong option");
            }
        }
    }
}