using System;
using System.Collections.Generic;

class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public override string ToString()
    {
        return $"{Name} {Age}";
    }
}

class NameComparator : IComparer<Person>
{
    public int Compare(Person x, Person y)
    {
        int result = x.Name.Length.CompareTo(y.Name.Length);
        if (result == 0)
        {
            char firstX = char.ToLower(x.Name[0]);
            char firstY = char.ToLower(y.Name[0]);
            result = firstX.CompareTo(firstY);
        }
        return result;
    }
}

class AgeComparator : IComparer<Person>
{
    public int Compare(Person x, Person y)
    {
        return x.Age.CompareTo(y.Age);
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Write("Введіть кількість людей: ");
        int n = int.Parse(Console.ReadLine());

        SortedSet<Person> byName = new SortedSet<Person>(new NameComparator());
        SortedSet<Person> byAge = new SortedSet<Person>(new AgeComparator());

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введіть дані людини {i + 1} (Ім'я Вік): ");
            var parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string name = parts[0];
            int age = int.Parse(parts[1]);

            Person person = new Person(name, age);
            byName.Add(person);
            byAge.Add(person);
        }

        Console.WriteLine("=== Сортування за іменем ===");
        foreach (var person in byName)
        {
            Console.WriteLine(person);
        }

        Console.WriteLine("=== Сортування за віком ===");
        foreach (var person in byAge)
        {
            Console.WriteLine(person);
        }
    }
}