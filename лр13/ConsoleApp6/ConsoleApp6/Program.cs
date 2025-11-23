using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var students = new List<(string First, string Last, string Phone)>();
        string line;
        while ((line = Console.ReadLine()) != "END")
        {
            var p = line.Split();
            students.Add((p[0], p[1], p[2]));
        }

        var result = students
            .Where(s => s.Phone.StartsWith("02") || s.Phone.StartsWith("+3592"))
            .Select(s => $"{s.First} {s.Last}");

        foreach (var s in result)
            Console.WriteLine(s);
    }
}
