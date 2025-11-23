using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var students = new List<(string FacNum, List<int> Grades)>();
        string line;
        while ((line = Console.ReadLine()) != "END")
        {
            var p = line.Split();
            students.Add((p[0], p.Skip(1).Select(int.Parse).ToList()));
        }

        var result = students
            .Where(s => s.FacNum.Substring(4, 2) == "12" || s.FacNum.Substring(4, 2) == "13" || s.FacNum.Substring(4, 2) == "14" || s.FacNum.Substring(4, 2) == "15")
            .Select(s => string.Join(" ", s.Grades));

        foreach (var s in result)
            Console.WriteLine(s);
    }
}
