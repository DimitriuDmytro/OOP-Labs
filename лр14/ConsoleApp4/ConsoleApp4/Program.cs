using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть початок і кінець діапазону (наприклад: 1 10):");

        var range = Console.ReadLine()
            .Split()
            .Select(int.Parse)
            .ToArray();

        Console.WriteLine("Введіть команду (even / odd):");
        string command = Console.ReadLine();

        int start = range[0];
        int end = range[1];

        Predicate<int> filter = command == "even"
            ? n => n % 2 == 0
            : n => n % 2 != 0;

        Console.WriteLine("Результат:");
        for (int i = start; i <= end; i++)
            if (filter(i))
                Console.Write(i + " ");
    }
}
