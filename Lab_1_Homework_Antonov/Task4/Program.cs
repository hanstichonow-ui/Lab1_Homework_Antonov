using System;

namespace Lab1_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите ваше имя: ");
            string name = Console.ReadLine();

            Console.Write("Введите ваш возраст: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите ваш город: ");
            string city = Console.ReadLine();

            Console.Write("Введите ваше любимое число: ");
            int favoriteNumber = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите температуру в °C: ");
            double celsius = Convert.ToDouble(Console.ReadLine());

            int nextAge = age + 1;
            int square = favoriteNumber * favoriteNumber;
            double fahrenheit = celsius * 9 / 5 + 32;

            Console.WriteLine();
            Console.WriteLine("=== ПЕРСОНАЛЬНЫЙ ПРОФИЛЬ ===");
            Console.WriteLine();

            Console.WriteLine($"Привет, {name}!");
            Console.WriteLine($"Тебе {age} лет.");
            Console.WriteLine($"В следующем году тебе будет {nextAge}.");
            Console.WriteLine();

            Console.WriteLine($"Ты живешь в городе {city}.");
            Console.WriteLine($"Твое любимое число: {favoriteNumber} (в квадрате: {square})");
            Console.WriteLine();

            Console.WriteLine("Температура за окном:");
            Console.WriteLine($"- В Цельсиях: {celsius}°C");
            Console.WriteLine($"- В Фаренгейтах: {fahrenheit}°F");
            Console.WriteLine();

            Console.WriteLine("=== КОНЕЦ ПРОФИЛЯ ===");
        }
    }
}