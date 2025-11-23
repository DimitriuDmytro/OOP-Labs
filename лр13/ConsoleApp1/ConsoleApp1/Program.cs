using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var students = new List<(string First, string Last, int Group)>();
        string line;
        while ((line = Console.ReadLine()) != "END")
        {
            var p = line.Split();
            students.Add((p[0], p[1], int.Parse(p[2])));
        }

        var result = students
            .Where(s => s.Group == 2)
            .OrderBy(s => s.First)
            .Select(s => $"{s.First} {s.Last}");

        foreach (var s in result)
            Console.WriteLine(s);
    }
}
