using System;
using System.Linq;
using System.Collections.Generic;

class StudentSpecialty
{
    public string SpecialtyName { get; set; }
    public string FacNum { get; set; }
}

class Student
{
    public string FacNum { get; set; }
    public string Name { get; set; }
}

class Program
{
    static void Main()
    {
        var specialties = new List<StudentSpecialty>();
        var students = new List<Student>();

        string line;
        while ((line = Console.ReadLine()) != "Students:")
        {
            var p = line.Split();
            specialties.Add(new StudentSpecialty { SpecialtyName = p[0] + " " + p[1], FacNum = p[2] });
        }

        while ((line = Console.ReadLine()) != "END")
        {
            var p = line.Split();
            students.Add(new Student { FacNum = p[0], Name = p[1] + " " + p[2] });
        }

        var result = students
            .Join(specialties, s => s.FacNum, sp => sp.FacNum, (s, sp) => new { s.Name, s.FacNum, sp.SpecialtyName })
            .OrderBy(r => r.Name);

        foreach (var r in result)
            Console.WriteLine($"{r.Name} {r.FacNum} {r.SpecialtyName}");
    }
}
