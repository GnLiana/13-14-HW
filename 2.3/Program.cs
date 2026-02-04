using System;
using System.Diagnostics;
using System.Linq;

class Program
{
    static void Main()
    {
        double[] numbers = GenerateNumbers(1000000);

        Console.WriteLine("Вычисление суммы квадратов:");

        var stopwatch = Stopwatch.StartNew();
        double sumSquaresParallel = numbers.AsParallel()
            .Select(x => x * x)
            .Sum();
        stopwatch.Stop();

        Console.WriteLine($"Сумма квадратов (PLINQ): {sumSquaresParallel:F2}");
        Console.WriteLine($"Время выполнения: {stopwatch.ElapsedMilliseconds} мс");

        Console.WriteLine("\nСумма квадратов положительных чисел:");
        stopwatch.Restart();
        double sumPositiveSquares = numbers.AsParallel()
            .Where(x => x > 0)
            .Select(x => x * x)
            .Sum();
        stopwatch.Stop();

        Console.WriteLine($"Результат: {sumPositiveSquares:F2}");
        Console.WriteLine($"Время выполнения: {stopwatch.ElapsedMilliseconds} мс");
        Console.WriteLine("\nНесколько статистик (одним запросом):");

        var stats = numbers.AsParallel()
            .Aggregate(
                new { Count = 0, Sum = 0.0, SumSquares = 0.0 },
                (acc, num) => new {
                    Count = acc.Count + 1,
                    Sum = acc.Sum + num,
                    SumSquares = acc.SumSquares + num * num
                },
                (acc1, acc2) => new {
                    Count = acc1.Count + acc2.Count,
                    Sum = acc1.Sum + acc2.Sum,
                    SumSquares = acc1.SumSquares + acc2.SumSquares
                },
                acc => new {
                    Count = acc.Count,
                    Sum = acc.Sum,
                    Average = acc.Sum / acc.Count,
                    SumSquares = acc.SumSquares,
                    Variance = (acc.SumSquares / acc.Count) - Math.Pow(acc.Sum / acc.Count, 2)
                }
            );

        Console.WriteLine($"Количество: {stats.Count}");
        Console.WriteLine($"Сумма: {stats.Sum:F2}");
        Console.WriteLine($"Среднее: {stats.Average:F2}");
        Console.WriteLine($"Сумма квадратов: {stats.SumSquares:F2}");
        Console.WriteLine($"Дисперсия: {stats.Variance:F4}");

        Console.WriteLine("\nСравнение с LINQ");
        stopwatch.Restart();
        double sumSquaresSequential = numbers
            .Select(x => x * x)
            .Sum();
        stopwatch.Stop();

        Console.WriteLine($"Сумма квадратов (LINQ): {sumSquaresSequential:F2}");
        Console.WriteLine($"Время выполнения: {stopwatch.ElapsedMilliseconds} мс");
    }

    static double[] GenerateNumbers(int count)
    {
        Random rand = new Random();
        double[] numbers = new double[count];

        for (int i = 0; i < count; i++)
        {
            numbers[i] = rand.NextDouble() * 100 - 50;
        }

        return numbers;
    }
}