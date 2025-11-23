using System;
using System.Collections.Generic;

class Person : IComparable<Person>
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }

    public Person(string name, int age, string city)
    {
        Name = name;
        Age = age;
        City = city;
    }

    public int CompareTo(Person other)
    {
        if (other == null) return 1;

        int nameCompare = Name.CompareTo(other.Name);
        if (nameCompare != 0) return nameCompare;

        int ageCompare = Age.CompareTo(other.Age);
        if (ageCompare != 0) return ageCompare;

        return City.CompareTo(other.City);
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== Програма 'Comparing Objects' ===");
        Console.WriteLine("Вводьте дані у форматі: Ім'я Вік Місто");
        Console.WriteLine("Введіть 'END', щоб завершити введення людей.\n");

        List<Person> people = new List<Person>();

        while (true)
        {
            Console.Write("Введіть людину: ");
            string input = Console.ReadLine();

            if (input == "END")
                break;

            var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 3)
            {
                Console.WriteLine("Некоректне введення! Спробуйте ще раз.");
                continue;
            }

            string name = parts[0];
            int age = int.Parse(parts[1]);
            string city = parts[2];

            people.Add(new Person(name, age, city));
        }

        Console.Write("Введіть номер людини для порівняння: ");
        int index = int.Parse(Console.ReadLine()) - 1;

        if (index < 0 || index >= people.Count)
        {
            Console.WriteLine("Некоректний номер людини!");
            return;
        }

        Person target = people[index];
        int equalCount = 0;

        foreach (var person in people)
        {
            if (target.CompareTo(person) == 0)
            {
                equalCount++;
            }
        }

        if (equalCount == 1)
        {
            Console.WriteLine("No matches");
        }
        else
        {
            int notEqualCount = people.Count - equalCount;
            Console.WriteLine($"{equalCount} {notEqualCount} {people.Count}");
        }
    }
}