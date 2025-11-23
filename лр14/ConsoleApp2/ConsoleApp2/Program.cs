using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть імена:");

        var names = Console.ReadLine()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        Action<string> printSir = name => Console.WriteLine("Sir " + name);

        Console.WriteLine("Результат:");
        foreach (var name in names)
            printSir(name);
    }
}

