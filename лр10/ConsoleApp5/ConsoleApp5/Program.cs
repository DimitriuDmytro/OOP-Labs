using System;
using System.Collections.Generic;
using System.Linq;

class Pet
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Kind { get; set; }

    public Pet(string name, int age, string kind)
    {
        Name = name;
        Age = age;
        Kind = kind;
    }

    public override string ToString()
    {
        return $"{Name} {Age} {Kind}";
    }
}

class Clinic
{
    private Pet[] rooms;
    public string Name { get; set; }

    public Clinic(string name, int roomsCount)
    {
        if (roomsCount % 2 == 0)
            throw new InvalidOperationException();

        Name = name;
        rooms = new Pet[roomsCount];
    }

    public bool Add(Pet pet)
    {
        int center = rooms.Length / 2;
        for (int i = 0; i < rooms.Length; i++)
        {
            int index = center - i;
            if (index >= 0 && rooms[index] == null)
            {
                rooms[index] = pet;
                return true;
            }

            index = center + i;
            if (index < rooms.Length && rooms[index] == null)
            {
                rooms[index] = pet;
                return true;
            }
        }
        return false;
    }

    public bool Release()
    {
        int center = rooms.Length / 2;

        for (int i = center; i < rooms.Length; i++)
        {
            if (rooms[i] != null)
            {
                rooms[i] = null;
                return true;
            }
        }

        for (int i = 0; i < center; i++)
        {
            if (rooms[i] != null)
            {
                rooms[i] = null;
                return true;
            }
        }
        return false;
    }

    public bool HasEmptyRooms()
    {
        return rooms.Any(r => r == null);
    }

    public void Print()
    {
        for (int i = 0; i < rooms.Length; i++)
        {
            if (rooms[i] == null)
                Console.WriteLine("Кімната порожня");
            else
                Console.WriteLine(rooms[i]);
        }
    }

    public void Print(int room)
    {
        if (rooms[room - 1] == null)
            Console.WriteLine("Кімната порожня");
        else
            Console.WriteLine(rooms[room - 1]);
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введіть кількість команд: ");
        int n = int.Parse(Console.ReadLine());

        var pets = new Dictionary<string, Pet>();
        var clinics = new Dictionary<string, Clinic>();

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введіть команду {i + 1}: ");
            var input = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string command = input[0];

            try
            {
                switch (command)
                {
                    case "Create":
                        if (input[1] == "Pet")
                        {
                            string name = input[2];
                            int age = int.Parse(input[3]);
                            string kind = input[4];
                            pets[name] = new Pet(name, age, kind);
                        }
                        else if (input[1] == "Clinic")
                        {
                            string name = input[2];
                            int rooms = int.Parse(input[3]);
                            clinics[name] = new Clinic(name, rooms);
                        }
                        break;

                    case "Add":
                        {
                            string petName = input[1];
                            string clinicName = input[2];
                            if (!pets.ContainsKey(petName))
                                throw new InvalidOperationException();
                            Console.WriteLine(clinics[clinicName].Add(pets[petName]));
                        }
                        break;
                    case "Release":
                        {
                            string clinicName = input[1];
                            Console.WriteLine(clinics[clinicName].Release());
                        }
                        break;

                    case "HasEmptyRooms":
                        {
                            string clinicName = input[1];
                            Console.WriteLine(clinics[clinicName].HasEmptyRooms());
                        }
                        break;

                    case "Print":
                        {
                            string clinicName = input[1];
                            if (input.Length == 3)
                            {
                                int room = int.Parse(input[2]);
                                clinics[clinicName].Print(room);
                            }
                            else
                            {
                                clinics[clinicName].Print();
                            }
                        }
                        break;
                }
            }
            catch
            {
                Console.WriteLine("Invalid Operation!");
            }
        }
    }
}