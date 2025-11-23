using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть цілі числа:");

        var nums = Console.ReadLine()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToArray();

        Func<int[], int> findMin = arr => arr.Min();

        Console.WriteLine("Найменше число: " + findMin(nums));
    }
}
