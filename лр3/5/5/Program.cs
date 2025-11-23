using System;

class Car
{
    public string Model;
    public double FuelAmount;
    public double FuelConsumptionPerKm;
    public int DistanceTraveled;

    public Car(string model, double fuelAmount, double fuelConsumptionPerKm)
    {
        Model = model;
        FuelAmount = fuelAmount;
        FuelConsumptionPerKm = fuelConsumptionPerKm;
        DistanceTraveled = 0;
    }

    public bool Drive(int kilometers)
    {
        double neededFuel = kilometers * FuelConsumptionPerKm;
        if (neededFuel <= FuelAmount)
        {
            FuelAmount -= neededFuel;
            DistanceTraveled += kilometers;
            return true;
        }
        return false;
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Введіть кількість автомобілів: ");
        int n = int.Parse(Console.ReadLine());
        Car[] cars = new Car[n];

        Console.WriteLine("Введіть дані про автомобілі у форматі:");
        Console.WriteLine("Модель Початкове_паливо Витрата_на_км");

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Автомобіль {i + 1}: ");
            string[] input = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string model = input[0];
            double fuelAmount = double.Parse(input[1]);
            double fuelConsumption = double.Parse(input[2]);

            cars[i] = new Car(model, fuelAmount, fuelConsumption);
        }

        Console.WriteLine("Тепер можна вводити команди у форматі:");
        Console.WriteLine("Drive <Модель> <Кілометри>");
        Console.WriteLine("Або введіть 'End' для завершення.");

        while (true)
        {
            Console.Write("Команда: ");
            string command = Console.ReadLine();
            if (command == "End") break;

            string[] parts = command.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string action = parts[0];
            string model = parts[1];
            int kilometers = int.Parse(parts[2]);

            if (action == "Drive")
            {
                for (int i = 0; i < n; i++)
                {
                    if (cars[i].Model == model)
                    {
                        bool success = cars[i].Drive(kilometers);
                        if (!success)
                        {
                            Console.WriteLine("Недостатньо палива для руху");
                        }
                        break;
                    }
                }
            }
        }

        Console.WriteLine("Підсумковий стан автомобілів:");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"{cars[i].Model} {cars[i].FuelAmount:F2} {cars[i].DistanceTraveled}");
        }
    }
}
