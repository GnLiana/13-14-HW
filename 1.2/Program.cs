using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        int[] fibonacciNumbers = { 10, 20, 30, 35, 40 };
        ConcurrentDictionary<int, long> results = new ConcurrentDictionary<int, long>();

        Console.WriteLine("Параллельное вычисление чисел Фибоначчи:");

        var stopwatch = Stopwatch.StartNew();

        Parallel.ForEach(fibonacciNumbers, n =>
        {
            long fib = CalculateFibonacci(n);
            results[n] = fib;
            Console.WriteLine($"F({n}) = {fib} (поток {Task.CurrentId})");
        });

        stopwatch.Stop();
        Console.WriteLine($"Время выполнения: {stopwatch.ElapsedMilliseconds} мс");

        Console.WriteLine("\nВсе результаты:");
        foreach (var kvp in results.OrderBy(x => x.Key))
        {
            Console.WriteLine($"F({kvp.Key}) = {kvp.Value}");
        }
    }

    static long CalculateFibonacci(int n)
    {
        if (n <= 1) return n;

        long a = 0, b = 1, result = 0;
        for (int i = 2; i <= n; i++)
        {
            result = a + b;
            a = b;
            b = result;
            Task.Delay(5).Wait();
        }
        return result;
    }

    static long FibonacciRecursive(int n)
    {
        if (n <= 1) return n;
        return FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2);
    }
}