using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

class Program
{
    static void Main()
    {
        int limit = 1000000;

        Console.WriteLine($"Поиск простых чисел до {limit}:");

        var stopwatch = Stopwatch.StartNew();
        var primeNumbersParallel = Enumerable.Range(2, limit - 1)
            .AsParallel()
            .WithDegreeOfParallelism(Environment.ProcessorCount)
            .Where(IsPrime)
            .OrderBy(n => n)  
            .ToArray();
        stopwatch.Stop();

        Console.WriteLine($"Найдено простых чисел: {primeNumbersParallel.Length}");
        Console.WriteLine($"Время выполнения (PLINQ): {stopwatch.ElapsedMilliseconds} мс");

        Console.WriteLine("Последние 10 простых чисел:");
        if (primeNumbersParallel.Length >= 10)
        {
            for (int i = primeNumbersParallel.Length - 10; i < primeNumbersParallel.Length; i++)
            {
                Console.Write($"{primeNumbersParallel[i]}, ");
            }
        }
        Console.WriteLine();

        stopwatch.Restart();
        var primeNumbersSequential = Enumerable.Range(2, limit - 1)
            .Where(IsPrime)
            .ToArray();
        stopwatch.Stop();

        Console.WriteLine($"\nНайдено простых чисел: {primeNumbersSequential.Length}");
        Console.WriteLine($"Время выполнения (LINQ): {stopwatch.ElapsedMilliseconds} мс");
    }

    static bool IsPrime(int number)
    {
        if (number < 2) return false;
        if (number == 2) return true;
        if (number % 2 == 0) return false;

        int boundary = (int)Math.Sqrt(number);
        for (int i = 3; i <= boundary; i += 2)
        {
            if (number % i == 0)
                return false;
        }
        return true;
    }
}