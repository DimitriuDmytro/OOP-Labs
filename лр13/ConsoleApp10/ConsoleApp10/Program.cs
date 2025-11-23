using System;
using System.Linq;
using System.Collections.Generic;

class Person
{
    public string Name { get; set; }
    public int Group { get; set; }
}

class Program
{
    static void Main()
    {
        var people = new List<Person>();
        string line;
        while ((line = Console.ReadLine()) != "END")
        {
            var p = line.Split();
            people.Add(new Person { Name = p[0] + " " + p[1], Group = int.Parse(p[2]) });
        }

        var grouped = people
            .GroupBy(p => p.Group)
            .OrderBy(g => g.Key);

        foreach (var g in grouped)
            Console.WriteLine($"{g.Key} - {string.Join(", ", g.Select(p => p.Name))}");
    }
}
