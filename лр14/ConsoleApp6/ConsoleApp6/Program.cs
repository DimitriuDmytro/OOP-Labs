using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть числа:");

        var nums = Console.ReadLine()
            .Split()
            .Select(int.Parse)
            .Reverse()
            .ToList();

        Console.WriteLine("Введіть дільник:");
        int divisor = int.Parse(Console.ReadLine());

        Predicate<int> remove = n => n % divisor == 0;

        var result = nums.Where(n => !remove(n));

        Console.WriteLine("Результат:");
        Console.WriteLine(string.Join(" ", result));
    }
}
