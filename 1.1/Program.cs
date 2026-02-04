using System;
using System.Diagnostics;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        int[] numbers = { 5, 10, 15, 20, 25 };
        long[] results = new long[numbers.Length];

        Console.WriteLine("Параллельное вычисление факториалов:");

        var stopwatch = Stopwatch.StartNew();

        Parallel.For(0, numbers.Length, i =>
        {
            results[i] = CalculateFactorial(numbers[i]);
            Console.WriteLine($"Факториал {numbers[i]} = {results[i]} (поток {Task.CurrentId})");
        });

        stopwatch.Stop();
        Console.WriteLine($"Время выполнения: {stopwatch.ElapsedMilliseconds} мс");

        Console.WriteLine("\nПоследовательное вычисление:");
        stopwatch.Restart();

        for (int i = 0; i < numbers.Length; i++)
        {
            long result = CalculateFactorial(numbers[i]);
            Console.WriteLine($"Факториал {numbers[i]} = {result}");
        }

        stopwatch.Stop();
        Console.WriteLine($"Время выполнения: {stopwatch.ElapsedMilliseconds} мс");
    }

    static long CalculateFactorial(int n)
    {
        long result = 1;
        for (int i = 2; i <= n; i++)
        {
            result *= i;
            Task.Delay(10).Wait();
        }
        return result;
    }
}