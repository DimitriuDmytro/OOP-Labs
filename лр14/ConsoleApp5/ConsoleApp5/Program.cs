using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть список чисел:");

        var numbers = Console.ReadLine()
            .Split()
            .Select(int.Parse)
            .ToList();

        Console.WriteLine("Команди: add | subtract | multiply | print | end");

        while (true)
        {
            Console.Write("Введіть команду: ");
            string cmd = Console.ReadLine();

            if (cmd == "end")
                break;

            if (cmd == "add")
            {
                numbers = numbers.Select(x => x + 1).ToList();
                Console.WriteLine("Результат: " + string.Join(" ", numbers));
            }
            else if (cmd == "subtract")
            {
                numbers = numbers.Select(x => x - 1).ToList();
                Console.WriteLine("Результат: " + string.Join(" ", numbers));
            }
            else if (cmd == "multiply")
            {
                numbers = numbers.Select(x => x * 2).ToList();
                Console.WriteLine("Результат: " + string.Join(" ", numbers));
            }
            else if (cmd == "print")
            {
                Console.WriteLine("Результат: " + string.Join(" ", numbers));
            }
        }
    }
}
