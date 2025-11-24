using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Metodu
{
    internal class Program
    {

        // 1. Калькулятор
        static double Calculator(double a, double b, string op)
        {
            if (op == "+")
                return a + b;
            else if (op == "-")
                return a - b;
            else if (op == "*")
                return a * b;
            else if (op == "/")
                return b != 0 ? a / b : throw new DivideByZeroException();
            else
                throw new ArgumentException("Невідомий оператор");
        }



        // 2. Перевірка простого числа
        static bool IsPrime(int n)
        {
            if (n <= 1) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
                if (n % i == 0) return false;
            return true;
        }

        // 3. Конвертація валют
        static double ConvertCurrency(double amount, double rate)
        {
            return amount * rate;
        }

        // 4. Найменший і найбільший елемент масиву
        static (int min, int max) MinMax(int[] arr)
        {
            int min = arr[0], max = arr[0];

            foreach (var item in arr)
            {
                if (item < min) min = item;
                if (item > max) max = item;
            }

            return (min, max);
        }

        // 5. Підрахунок голосних і приголосних
        static (int vowels, int consonants) CountLetters(string text)
        {
            string vowelsList = "aeiouаеёиоуыэюя";
            int vowels = 0, consonants = 0;

            foreach (char c in text.ToLower())
            {
                if (char.IsLetter(c))
                {
                    if (vowelsList.Contains(c)) vowels++;
                    else consonants++;
                }
            }

            return (vowels, consonants);
        }

        // 6. Геометричний калькулятор
        static double CircleArea(double r) => Math.PI * r * r;
        static double RectangleArea(double a, double b) => a * b;
        static double CubeVolume(double side) => side * side * side;

        static void Main()
        {
            //  1. Калькулятор 
            Console.WriteLine("1) Калькулятор");
            Console.WriteLine(Calculator(10, 5, "+"));
            Console.WriteLine(Calculator(10, 5, "*"));

            //  2. Просте число 
            Console.WriteLine("\n2) Перевірка на просте число");
            Console.WriteLine(IsPrime(17)); // True
            Console.WriteLine(IsPrime(20)); // False

            //  3. Конвертація валют 
            Console.WriteLine("\n3) Конвертація валют");
            double usd = 100;
            double rate = 41.2;
            Console.WriteLine($"100$ = {ConvertCurrency(usd, rate)} грн");

            // 4. Мін/макс
            Console.WriteLine("\n4) Мін і Макс у масиві");
            int[] arr = { 5, 2, 9, -1, 4 };
            var mm = MinMax(arr);
            Console.WriteLine($"Min: {mm.min}, Max: {mm.max}");

            //  5. Голосні/приголосні 
            Console.WriteLine("\n5) Голосні та приголосні");
            var cnt = CountLetters("Hello Привіт");
            Console.WriteLine($"Голосних: {cnt.vowels}, Приголосних: {cnt.consonants}");

            //  6. Геометрія 
            Console.WriteLine("\n6) Геометричний калькулятор");
            Console.WriteLine($"Площа круга (r=5): {CircleArea(5)}");
            Console.WriteLine($"Площа прямокутника (3x7): {RectangleArea(3, 7)}");
            Console.WriteLine($"Обʼєм куба (side=4): {CubeVolume(4)}");
        }
    }
}
