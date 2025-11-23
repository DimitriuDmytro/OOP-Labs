using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var students = new List<(string First, string Last)>();
        string line;
        while ((line = Console.ReadLine()) != "END")
        {
            var p = line.Split();
            students.Add((p[0], p[1]));
        }

        var result = students
            .OrderBy(s => s.Last)
            .ThenByDescending(s => s.First)
            .Select(s => $"{s.First} {s.Last}");

        foreach (var s in result)
            Console.WriteLine(s);
    }
}
