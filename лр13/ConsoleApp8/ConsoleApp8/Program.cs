using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var students = new List<(string First, string Last, List<int> Grades)>();
        string line;
        while ((line = Console.ReadLine()) != "END")
        {
            var p = line.Split();
            var grades = p.Skip(2).Select(int.Parse).ToList();
            students.Add((p[0], p[1], grades));
        }

        var result = students
            .Where(s => s.Grades.Count(g => g <= 3) >= 2)
            .Select(s => $"{s.First} {s.Last}");

        foreach (var s in result)
            Console.WriteLine(s);
    }
}
