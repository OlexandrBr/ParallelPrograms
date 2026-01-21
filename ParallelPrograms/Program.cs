using System;

namespace UniqueNumbersPLINQ
{
    internal class Program
    {
        static void Main()
        {
            string path = "num.txt";

            if (!System.IO.File.Exists(path))
            {
                Console.WriteLine("Файл numbers.txt не знайдено");
                return;
            }

            int result = Logic.CountUnique(path);

            Console.WriteLine($"Кількість унікальних чисел: {result}");
        }
    }
}