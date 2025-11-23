using System;

class Engine
{
    public string Model;
    public int Power;
    public string Displacement;
    public string Efficiency;

    public Engine(string model, int power)
    {
        Model = model;
        Power = power;
        Displacement = "н/д";
        Efficiency = "н/д";
    }
}

class Car
{
    public string Model;
    public Engine Engine;
    public string Weight;
    public string Color;

    public Car(string model, Engine engine)
    {
        Model = model;
        Engine = engine;
        Weight = "н/д";
        Color = "н/д";
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Введіть кількість двигунів: ");
        int n = int.Parse(Console.ReadLine());
        Engine[] engines = new Engine[n];

        Console.WriteLine("Введіть дані про двигуни у форматі:");
        Console.WriteLine("Модель Потужність [Робочий_об’єм] [Ефективність]");

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Двигун {i + 1}: ");
            string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string model = parts[0];
            int power = int.Parse(parts[1]);

            Engine engine = new Engine(model, power);

            if (parts.Length == 3)
            {
                if (IsNumber(parts[2])) engine.Displacement = parts[2];
                else engine.Efficiency = parts[2];
            }
            else if (parts.Length == 4)
            {
                engine.Displacement = parts[2];
                engine.Efficiency = parts[3];
            }

            engines[i] = engine;
        }

        Console.Write("Введіть кількість автомобілів: ");
        int m = int.Parse(Console.ReadLine());
        Car[] cars = new Car[m];

        Console.WriteLine("Введіть дані про автомобілі у форматі:");
        Console.WriteLine("Модель Модель_двигуна [Вага] [Колір]");

        for (int i = 0; i < m; i++)
        {
            Console.Write($"Автомобіль {i + 1}: ");
            string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string model = parts[0];
            string engineModel = parts[1];

            Engine engine = null;
            for (int j = 0; j < n; j++)
            {
                if (engines[j].Model == engineModel)
                {
                    engine = engines[j];
                    break;
                }
            }

            Car car = new Car(model, engine);

            if (parts.Length == 3)
            {
                if (IsNumber(parts[2])) car.Weight = parts[2];
                else car.Color = parts[2];
            }
            else if (parts.Length == 4)
            {
                car.Weight = parts[2];
                car.Color = parts[3];
            }

            cars[i] = car;
        }

        Console.WriteLine("Результат:");
        for (int i = 0; i < m; i++)
        {
            Console.WriteLine($"{cars[i].Model}:");
            Console.WriteLine($"  {cars[i].Engine.Model}:");
            Console.WriteLine($"    Потужність: {cars[i].Engine.Power}");
            Console.WriteLine($"    Робочий об’єм: {cars[i].Engine.Displacement}");
            Console.WriteLine($"    Ефективність: {cars[i].Engine.Efficiency}");
            Console.WriteLine($"  Вага: {cars[i].Weight}");
            Console.WriteLine($"  Колір: {cars[i].Color}");
        }
    }

    static bool IsNumber(string value)
    {
        foreach (char c in value)
        {
            if (!char.IsDigit(c)) return false;
        }
        return true;
    }
}
