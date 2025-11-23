using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть список гостей:");
        var people = Console.ReadLine().Split().ToList();

        Console.WriteLine("Команди: Remove/Double StartsWith|EndsWith|Length параметр");
        Console.WriteLine("Для завершення введіть: Party!");

        while (true)
        {
            Console.Write("Введіть команду: ");
            string line = Console.ReadLine();

            if (line == "Party!")
                break;

            var parts = line.Split();
            string action = parts[0];
            string filterType = parts[1];
            string parameter = parts[2];

            Func<string, bool> match = filterType switch
            {
                "StartsWith" => n => n.StartsWith(parameter),
                "EndsWith" => n => n.EndsWith(parameter),
                "Length" => n => n.Length == int.Parse(parameter),
                _ => null
            };

            if (action == "Remove")
            {
                people.RemoveAll(p => match(p));
            }
            else if (action == "Double")
            {
                var matches = people.Where(p => match(p)).ToList();

                foreach (var m in matches)
                    people.Insert(people.IndexOf(m), m);
            }
        }

        Console.WriteLine();

        if (people.Count == 0)
            Console.WriteLine("Nobody is going to the party!");
        else
            Console.WriteLine(string.Join(", ", people) + " are going to the party!");
    }
}
