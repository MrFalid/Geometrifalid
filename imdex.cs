using System;

namespace LeapYearChecker
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите год для проверки: ");
            string input = Console.ReadLine();
            int year;

            // Проверяем, что пользователь ввел именно число
            if (int.TryParse(input, out year))
            {
                // Используем условный оператор if... else
                // Год високосный, если он делится на 4 И (не делится на 100 ИЛИ делится на 400)
                if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
                {
                    Console.WriteLine($"Год {year} является високосным (366 дней).");
                }
                else
                {
                    Console.WriteLine($"Год {year} НЕ является високосным (365 дней).");
                }
            }
            else
            {
                Console.WriteLine("Ошибка: пожалуйста, введите целое число.");
            }

            Console.ReadKey(); // Задержка консоли
        }
    }
}
