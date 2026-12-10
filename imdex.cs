using System;

namespace IdealWeightCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ваш рост (см): ");
            double height = double.Parse(Console.ReadLine());

            Console.Write("Ваш вес (кг): ");
            double weight = double.Parse(Console.ReadLine());

            double idealWeight = height - 100;
            double difference = weight - idealWeight;

            if (difference > 0)
            {
                Console.WriteLine($"Вам необходимо похудеть на {difference} кг");
            }
            else if (difference < 0)
            {
                Console.WriteLine($"Вам необходимо поправиться на {Math.Abs(difference)} кг");
            }
            else
            {
                Console.WriteLine("Ваш вес оптимален!");
            }

            Console.ReadKey();
        }
    }
}
