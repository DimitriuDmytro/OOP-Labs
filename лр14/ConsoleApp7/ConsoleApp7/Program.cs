using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть максимальну довжину імені:");
        int maxLen = int.Parse(Console.ReadLine());

        Console.WriteLine("Введіть імена:");
        var names = Console.ReadLine().Split();

        Predicate<string> filter = name => name.Length <= maxLen;

        Console.WriteLine("Підходящі імена:");
        foreach (var name in names)
            if (filter(name))
                Console.WriteLine(name);
    }
}
