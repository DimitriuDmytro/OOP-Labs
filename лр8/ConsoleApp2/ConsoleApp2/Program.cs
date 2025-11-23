using System;

abstract class Vehicle
{
    public double FuelQuantity { get; protected set; }
    public double FuelConsumption { get; protected set; }
    public double TankCapacity { get; protected set; }

    protected Vehicle(double fuelQuantity, double fuelConsumption, double tankCapacity)
    {
        if (fuelQuantity > tankCapacity)
            fuelQuantity = 0;

        FuelQuantity = fuelQuantity;
        FuelConsumption = fuelConsumption;
        TankCapacity = tankCapacity;
    }

    public virtual void Drive(double distance)
    {
        double neededFuel = distance * FuelConsumption;
        if (neededFuel > FuelQuantity)
        {
            Console.WriteLine($"{GetType().Name} не має достатньо пального для поїздки");
        }
        else
        {
            FuelQuantity -= neededFuel;
            Console.WriteLine($"{GetType().Name} проїхав {distance} км");
        }
    }

    public virtual void Refuel(double liters)
    {
        if (liters <= 0)
        {
            Console.WriteLine("Кількість пального повинна бути додатною");
            return;
        }

        if (FuelQuantity + liters > TankCapacity)
        {
            Console.WriteLine($"Неможливо залити {liters} літрів пального у бак");
            return;
        }

        FuelQuantity += liters;
    }
}

class Car : Vehicle
{
    public Car(double fuelQuantity, double fuelConsumption, double tankCapacity)
        : base(fuelQuantity, fuelConsumption + 0.9, tankCapacity)
    {
    }
}

class Truck : Vehicle
{
    public Truck(double fuelQuantity, double fuelConsumption, double tankCapacity)
        : base(fuelQuantity, fuelConsumption + 1.6, tankCapacity)
    {
    }

    public override void Refuel(double liters)
    {
        base.Refuel(liters * 0.95);
    }
}

class Bus : Vehicle
{
    public Bus(double fuelQuantity, double fuelConsumption, double tankCapacity)
        : base(fuelQuantity, fuelConsumption, tankCapacity)
    {
    }

    public override void Drive(double distance)
    {
        double neededFuel = distance * (FuelConsumption + 1.4);
        if (neededFuel > FuelQuantity)
        {
            Console.WriteLine("Bus не має достатньо пального для поїздки");
        }
        else
        {
            FuelQuantity -= neededFuel;
            Console.WriteLine($"Bus проїхав {distance} км з пасажирами");
        }
    }

    public void DriveEmpty(double distance)
    {
        double neededFuel = distance * FuelConsumption;
        if (neededFuel > FuelQuantity)
        {
            Console.WriteLine("Bus не має достатньо пального для поїздки");
        }
        else
        {
            FuelQuantity -= neededFuel;
            Console.WriteLine($"Bus проїхав {distance} км без пасажирів");
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть дані для легкового автомобіля (формат: Car {паливо} {витрата} {ємність бака}):");
        string[] carData = Console.ReadLine().Split(' ');
        Console.WriteLine("Введіть дані для вантажівки (формат: Truck {паливо} {витрата} {ємність бака}):");
        string[] truckData = Console.ReadLine().Split(' ');
        Console.WriteLine("Введіть дані для автобуса (формат: Bus {паливо} {витрата} {ємність бака}):");
        string[] busData = Console.ReadLine().Split(' ');

        Car car = new Car(double.Parse(carData[1]), double.Parse(carData[2]), double.Parse(carData[3]));
        Truck truck = new Truck(double.Parse(truckData[1]), double.Parse(truckData[2]), double.Parse(truckData[3]));
        Bus bus = new Bus(double.Parse(busData[1]), double.Parse(busData[2]), double.Parse(busData[3]));

        Console.WriteLine("Введіть кількість команд:");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine("Введіть команди (Drive/DriveEmpty/Refuel Car/Truck/Bus {значення}):");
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
                else if (vehicleType == "Bus")
                    bus.Drive(value);
            }
            else if (command == "DriveEmpty" && vehicleType == "Bus")
            {
                bus.DriveEmpty(value);
            }
            else if (command == "Refuel")
            {
                if (vehicleType == "Car")
                    car.Refuel(value);
                else if (vehicleType == "Truck")
                    truck.Refuel(value);
                else if (vehicleType == "Bus")
                    bus.Refuel(value);
            }
        }

        Console.WriteLine();
        Console.WriteLine($"Легковий автомобіль: {car.FuelQuantity:F2} л");
        Console.WriteLine($"Вантажівка: {truck.FuelQuantity:F2} л");
        Console.WriteLine($"Автобус: {bus.FuelQuantity:F2} л");
    }
}
