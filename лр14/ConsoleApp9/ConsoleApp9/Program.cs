using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть число N:");
        int N = int.Parse(Console.ReadLine());

        Console.WriteLine("Введіть набор дільників:");
        int[] divisors = Console.ReadLine()
            .Split()
            .Select(x => int.Parse(x))
            .Distinct()
            .ToArray();

        Func<int, bool> isDivisibleByAll = n => divisors.All(d => n % d == 0);

        var result = Enumerable.Range(1, N)
            .Where(isDivisibleByAll);

        Console.WriteLine("Результат:");
        Console.WriteLine(string.Join(" ", result));
    }
}
