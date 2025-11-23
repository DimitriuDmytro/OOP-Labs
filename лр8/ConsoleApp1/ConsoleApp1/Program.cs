using System;

abstract class Vehicle
{
    public double FuelQuantity { get; protected set; }
    public double FuelConsumption { get; protected set; }

    protected Vehicle(double fuelQuantity, double fuelConsumption)
    {
        FuelQuantity = fuelQuantity;
        FuelConsumption = fuelConsumption;
    }

    public abstract void Drive(double distance);
    public abstract void Refuel(double liters);
}

class Car : Vehicle
{
    private const double AirConditionerConsumption = 0.9;

    public Car(double fuelQuantity, double fuelConsumption)
        : base(fuelQuantity, fuelConsumption)
    {
    }

    public override void Drive(double distance)
    {
        double neededFuel = distance * (FuelConsumption + AirConditionerConsumption);
        if (FuelQuantity >= neededFuel)
        {
            FuelQuantity -= neededFuel;
            Console.WriteLine($"Car travelled {distance} km");
        }
        else
        {
            Console.WriteLine("Car needs refueling");
        }
    }

    public override void Refuel(double liters)
    {
        FuelQuantity += liters;
    }
}

class Truck : Vehicle
{
    private const double AirConditionerConsumption = 1.6;
    private const double FuelLeakFactor = 0.95;

    public Truck(double fuelQuantity, double fuelConsumption)
        : base(fuelQuantity, fuelConsumption)
    {
    }

    public override void Drive(double distance)
    {
        double neededFuel = distance * (FuelConsumption + AirConditionerConsumption);
        if (FuelQuantity >= neededFuel)
        {
            FuelQuantity -= neededFuel;
            Console.WriteLine($"Truck travelled {distance} km");
        }
        else
        {
            Console.WriteLine("Truck needs refueling");
        }
    }

    public override void Refuel(double liters)
    {
        FuelQuantity += liters * FuelLeakFactor;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть дані для легкового автомобіля (формат: Car {паливо} {витрата}):");
        string[] carData = Console.ReadLine().Split(' ');
        Console.WriteLine("Введіть дані для вантажівки (формат: Truck {паливо} {витрата}):");
        string[] truckData = Console.ReadLine().Split(' ');

        Car car = new Car(double.Parse(carData[1]), double.Parse(carData[2]));
        Truck truck = new Truck(double.Parse(truckData[1]), double.Parse(truckData[2]));

        Console.WriteLine("Введіть кількість команд:");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine("Введіть команди (Drive/Refuel Car/Truck {значення}):");
        for (int i = 0; i < n; i++)
        {
            string[] commandParts = Console.ReadLine().Split(' ');
            string command = commandParts[0];
            string vehicleType = commandParts[1];
            double value = double.Parse(commandParts[2]);

            if (command == "Drive")
            {
                if (vehicleType == "Car")
                    car.Drive(value);
                else if (vehicleType == "Truck")
                    truck.Drive(value);
            }
            else if (command == "Refuel")
            {
                if (vehicleType == "Car")
                    car.Refuel(value);
                else if (vehicleType == "Truck")
                    truck.Refuel(value);
            }
        }

        Console.WriteLine();
        Console.WriteLine($"Car: {car.FuelQuantity:F2}");
        Console.WriteLine($"Truck: {truck.FuelQuantity:F2}");
    }
}