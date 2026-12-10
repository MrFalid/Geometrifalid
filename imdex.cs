using System;

namespace NextDayCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите сегодняшнюю дату (число месяц год): ");
            
            // Читаем строку и разбиваем её на части по пробелам
            string[] input = Console.ReadLine().Split(new char[] { ' ', '.', ',', '/' }, StringSplitOptions.RemoveEmptyEntries);

            if (input.Length == 3)
            {
                int day = int.Parse(input[0]);
                int month = int.Parse(input[1]);
                int year = int.Parse(input[2]);

                // Определяем количество дней в текущем месяце
                int daysInMonth = 31; // По умолчанию 31

                if (month == 4 || month == 6 || month == 9 || month == 11)
                {
                    daysInMonth = 30;
                }
                else if (month == 2)
                {
                    // Проверка на високосный год
                    bool isLeapYear = (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
                    
                    if (isLeapYear)
                    {
                        daysInMonth = 29;
                    }
                    else
                    {
                        daysInMonth = 28;
                    }
                }

                // Вычисление завтрашней даты
                if (day < daysInMonth)
                {
                    // Если день не последний в месяце, просто прибавляем 1
                    day++;
                }
                else
                {
                    // Если день последний в месяце
                    day = 1;
                    
                    if (month == 12)
                    {
                        // Если это декабрь, переходим на январь следующего года
                        month = 1;
                        year++;
                    }
                    else
                    {
                        // Иначе просто переходим на следующий месяц
                        month++;
                    }
                }

                // Выводим результат, используя формат D2 для добавления ведущего нуля
                Console.WriteLine($"Завтра: {day:D2} {month:D2} {year}");
            }
            else
            {
                Console.WriteLine("Ошибка: неверный формат ввода. Введите дату как в примере (08 06 2012).");
            }

            Console.ReadKey(); // Задержка консоли перед закрытием
        }
    }
}
