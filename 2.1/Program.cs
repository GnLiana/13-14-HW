using System;
using System.Diagnostics;
using System.Linq;

class Program
{
    static void Main()
    {
        int[] numbers = Enumerable.Range(1, 1000000).ToArray();

        Console.WriteLine("Подсчет четных чисел с использованием PLINQ:");

        var stopwatch = Stopwatch.StartNew();
        long evenCountParallel = numbers.AsParallel()
            .Where(n => n % 2 == 0)
            .Count();
        stopwatch.Stop();

        Console.WriteLine($"Четных чисел: {evenCountParallel}");
        Console.WriteLine($"Время выполнения (PLINQ): {stopwatch.ElapsedMilliseconds} мс");

        stopwatch.Restart();
        long evenCountSequential = numbers
            .Where(n => n % 2 == 0)
            .Count();
        stopwatch.Stop();

        Console.WriteLine($"\nЧетных чисел: {evenCountSequential}");
        Console.WriteLine($"Время выполнения (LINQ): {stopwatch.ElapsedMilliseconds} мс");

        Console.WriteLine("\nДополнительные операции:");

        long sumEven = numbers.AsParallel()
            .Where(n => n % 2 == 0)
            .Sum();
        Console.WriteLine($"Сумма четных чисел: {sumEven}");

        double averageEven = numbers.AsParallel()
            .Where(n => n % 2 == 0)
            .Average();
        Console.WriteLine($"Среднее четных чисел: {averageEven:F2}");
    }
}