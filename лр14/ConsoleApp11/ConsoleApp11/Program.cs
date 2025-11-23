using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть список гостей:");
        var people = Console.ReadLine().Split().ToList();

        var filters = new Dictionary<string, Func<string, bool>>();

        Console.WriteLine("Команди: Add filter;...   Remove filter;...   Print");

        while (true)
        {
            Console.Write("Введіть команду: ");
            string line = Console.ReadLine();

            if (line == "Print")
                break;

            var parts = line.Split(';');
            string cmd = parts[0];
            string type = parts[1];
            string param = parts[2];

            string key = type + param;

            Func<string, bool> predicate = type switch
            {
                "Starts with" => n => n.StartsWith(param),
                "Ends with" => n => n.EndsWith(param),
                "Contains" => n => n.Contains(param),
                "Length" => n => n.Length == int.Parse(param),
                _ => null
            };

            if (cmd == "Add filter")
                filters[key] = predicate;

            else if (cmd == "Remove filter")
                filters.Remove(key);
        }

        foreach (var f in filters.Values)
            people = people.Where(p => !f(p)).ToList();

        Console.WriteLine("Результат:");
        Console.WriteLine(string.Join(" ", people));
    }
}
