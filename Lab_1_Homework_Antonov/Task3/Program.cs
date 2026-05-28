using System;

namespace Lab1_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите a: ");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите b: ");
            int b = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите c: ");
            int c = Convert.ToInt32(Console.ReadLine());

            int x = 5;

            int result = a * x * x + b * x + c;

            Console.WriteLine($"f(5) = {result}");
        }
    }
}