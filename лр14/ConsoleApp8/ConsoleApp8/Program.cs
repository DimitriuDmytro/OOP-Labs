using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть числа для сортування:");

        int[] nums = Console.ReadLine()
            .Split()
            .Select(int.Parse)
            .ToArray();

        Array.Sort(nums, (a, b) =>
        {
            if (a % 2 == 0 && b % 2 != 0)
                return -1;

            if (a % 2 != 0 && b % 2 == 0)
                return 1;

            return a.CompareTo(b);
        });

        Console.WriteLine("Результат:");
        Console.WriteLine(string.Join(" ", nums));
    }
}
