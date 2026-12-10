using System;

namespace WeekdayChecker
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите номер дня недели (от 1 до 7): ");
            string input = Console.ReadLine();
            int day;

            // Проверяем, что введено именно число
            if (int.TryParse(input, out day))
            {
                // Используем if... else для проверки условий
                if (day >= 1 && day <= 5)
                {
                    Console.WriteLine("Это рабочий день.");
                }
                else if (day == 6 || day == 7)
                {
                    Console.WriteLine("Это выходной день (суббота или воскресенье).");
                }
                else
                {
                    // Если ввели число, но оно вне диапазона 1-7
                    Console.WriteLine("Ошибка: число должно быть от 1 до 7.");
                }
            }
            else
            {
                // Если ввели текст или символы
                Console.WriteLine("Ошибка: пожалуйста, введите целое число.");
            }

            Console.ReadKey(); // Задержка консоли
        }
    }
}
