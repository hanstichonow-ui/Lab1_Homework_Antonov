using System;

namespace Lab1_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите имя: ");
            string name = Console.ReadLine();

            Console.Write("Введите возраст: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите любимый язык программирования: ");
            string language = Console.ReadLine();

            Console.WriteLine($"Привет, {name}!");
            Console.WriteLine($"Тебе {age} лет.");
            Console.WriteLine($"Твой любимый язык программирования — {language}.");
        }
    }
}