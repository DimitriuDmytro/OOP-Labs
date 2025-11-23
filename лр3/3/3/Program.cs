using System;

class Person
{
    private string name;
    private int age;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Age
    {
        get { return age; }
        set
        {
            if (value >= 0)
            {
                age = value;
            }
            else
            {
                Console.WriteLine("Вік не може бути від’ємним!");
            }
        }
    }

    public Person()
    {
        this.Name = "Без імені";
        this.Age = 1;
    }

    public Person(int age)
    {
        this.Name = "Без імені";
        this.Age = age;
    }

    public Person(string name, int age)
    {
        this.Name = name;
        this.Age = age;
    }

    public void Print()
    {
        Console.WriteLine($"Ім’я: {Name}, Вік: {Age}");
    }
}

class Family
{
    private Person[] members;
    private int memberCount;

    public Family(int size)
    {
        members = new Person[size];
        memberCount = 0;
    }

    public void AddMember(Person member)
    {
        if (memberCount < members.Length)
        {
            members[memberCount] = member;
            memberCount++;
        }
    }

    public Person GetOldestMember()
    {
        Person oldestMember = members[0];
        for (int i = 1; i < memberCount; i++)
        {
            if (members[i].Age > oldestMember.Age)
            {
                oldestMember = members[i];
            }
        }
        return oldestMember;
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Скільки людей ви хочете додати у сім’ю? ");
        int n = int.Parse(Console.ReadLine());
        Family family = new Family(n);

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введіть ім’я {i + 1}-ї людини: ");
            string name = Console.ReadLine();

            Console.Write($"Введіть вік {i + 1}-ї людини: ");
            int age = int.Parse(Console.ReadLine());

            Person person = new Person(name, age);
            family.AddMember(person);
        }

        Person oldestMember = family.GetOldestMember();
        Console.WriteLine($"Найстарший член сім’ї: {oldestMember.Name}, {oldestMember.Age} років");
    }
}
