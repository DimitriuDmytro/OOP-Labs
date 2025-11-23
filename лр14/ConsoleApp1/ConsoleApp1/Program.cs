using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть імена через пробіл:");

        var names = Console.ReadLine()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        Action<string> print = name => Console.WriteLine(name);

        Console.WriteLine("Результат:");
        foreach (var name in names)
            print(name);
    }
}
