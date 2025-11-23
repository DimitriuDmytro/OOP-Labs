using System;

namespace Society
{
    interface IIdentifiable
    {
        string Id { get; }
    }

    interface IBirthable
    {
        string Birthdate { get; }
    }

    interface IBuyer
    {
        int Food { get; }
        void BuyFood();
    }

    class Citizen : IIdentifiable, IBirthable, IBuyer
    {
        public string Name { get; private set; }
        public int Age { get; private set; }
        public string Id { get; private set; }
        public string Birthdate { get; private set; }
        public int Food { get; private set; }

        public Citizen(string name, int age, string id, string birthdate)
        {
            Name = name;
            Age = age;
            Id = id;
            Birthdate = birthdate;
            Food = 0;
        }

        public void BuyFood()
        {
            Food += 10;
        }
    }

    class Robot : IIdentifiable
    {
        public string Model { get; private set; }
        public string Id { get; private set; }

        public Robot(string model, string id)
        {
            Model = model;
            Id = id;
        }
    }

    class Pet : IBirthable
    {
        public string Name { get; private set; }
        public string Birthdate { get; private set; }

        public Pet(string name, string birthdate)
        {
            Name = name;
            Birthdate = birthdate;
        }
    }

    class Rebel : IBuyer
    {
        public string Name { get; private set; }
        public int Age { get; private set; }
        public string Group { get; private set; }
        public int Food { get; private set; }

        public Rebel(string name, int age, string group)
        {
            Name = name;
            Age = age;
            Group = group;
            Food = 0;
        }

        public void BuyFood()
        {
            Food += 5;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Введіть кількість осіб:");
            int n = int.Parse(Console.ReadLine());
            string[] names = new string[n];
            object[] buyers = new object[n];

            Console.WriteLine("Введіть дані для кожної особи:");
            Console.WriteLine("Формат для громадянина: <Ім'я> <Вік> <ID> <ДатаНародження>");
            Console.WriteLine("Формат для повстанця: <Ім'я> <Вік> <Група>");

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Особа {i + 1}: ");
                string[] input = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (input.Length == 4)
                {
                    buyers[i] = new Citizen(input[0], int.Parse(input[1]), input[2], input[3]);
                    names[i] = input[0];
                }
                else if (input.Length == 3)
                {
                    buyers[i] = new Rebel(input[0], int.Parse(input[1]), input[2]);
                    names[i] = input[0];
                }
                else
                {
                    Console.WriteLine("Некоректний формат, спробуйте ще раз!");
                    i--;
                }
            }

            Console.WriteLine("Тепер вводьте імена тих, хто купує їжу (по одному в рядок).");
            Console.WriteLine("Щоб завершити, введіть: End");

            int totalFood = 0;
            string command;
            while (true)
            {
                Console.Write("Ім'я покупця: ");
                command = Console.ReadLine();
                if (command == "End") break;

                for (int i = 0; i < buyers.Length; i++)
                {
                    if (names[i] == command)
                    {
                        if (buyers[i] is IBuyer buyer)
                        {
                            buyer.BuyFood();
                        }
                    }
                }
            }

            for (int i = 0; i < buyers.Length; i++)
            {
                if (buyers[i] is IBuyer buyer)
                {
                    totalFood += buyer.Food;
                }
            }

            Console.WriteLine("Загальна кількість купленої їжі:");
            Console.WriteLine(totalFood);
        }
    }
}
