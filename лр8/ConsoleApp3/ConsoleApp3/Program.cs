using System;
using System.Collections.Generic;

abstract class Food
{
    public int Quantity { get; protected set; }
    protected Food(int quantity)
    {
        Quantity = quantity;
    }
}

class Vegetable : Food
{
    public Vegetable(int quantity) : base(quantity) { }
}

class Fruit : Food
{
    public Fruit(int quantity) : base(quantity) { }
}

class Meat : Food
{
    public Meat(int quantity) : base(quantity) { }
}

class Seeds : Food
{
    public Seeds(int quantity) : base(quantity) { }
}

abstract class Animal
{
    public string Name { get; protected set; }
    public double Weight { get; protected set; }
    public int FoodEaten { get; protected set; }

    protected Animal(string name, double weight)
    {
        Name = name;
        Weight = weight;
        FoodEaten = 0;
    }

    public abstract void MakeSound();
    public abstract void Eat(Food food);
}

abstract class Bird : Animal
{
    public double WingSize { get; protected set; }

    protected Bird(string name, double weight, double wingSize)
        : base(name, weight)
    {
        WingSize = wingSize;
    }

    public override string ToString()
    {
        return $"{GetType().Name} [{Name}, {WingSize}, {Weight}, {FoodEaten}]";
    }
}

class Owl : Bird
{
    public Owl(string name, double weight, double wingSize)
        : base(name, weight, wingSize) { }

    public override void MakeSound()
    {
        Console.WriteLine("Hoot Hoot");
    }

    public override void Eat(Food food)
    {
        if (food is Meat)
        {
            Weight += 0.25 * food.Quantity;
            FoodEaten += food.Quantity;
        }
        else
        {
            Console.WriteLine($"Owl не їсть {food.GetType().Name}!");
        }
    }
}

class Hen : Bird
{
    public Hen(string name, double weight, double wingSize)
        : base(name, weight, wingSize) { }

    public override void MakeSound()
    {
        Console.WriteLine("Cluck");
    }

    public override void Eat(Food food)
    {
        Weight += 0.35 * food.Quantity;
        FoodEaten += food.Quantity;
    }
}

abstract class Mammal : Animal
{
    public string LivingRegion { get; protected set; }

    protected Mammal(string name, double weight, string livingRegion)
        : base(name, weight)
    {
        LivingRegion = livingRegion;
    }

    public override string ToString()
    {
        return $"{GetType().Name} [{Name}, {Weight}, {LivingRegion}, {FoodEaten}]";
    }
}

class Mouse : Mammal 
{
    public Mouse(string name, double weight, string livingRegion)
        : base(name, weight, livingRegion) { }

    public override void MakeSound()
    {
        Console.WriteLine("Squeak");
    }

    public override void Eat(Food food)
    {
        if (food is Vegetable || food is Fruit)
        {
            Weight += 0.10 * food.Quantity;
            FoodEaten += food.Quantity;
        }
        else
        {
            Console.WriteLine($"Mouse не їсть {food.GetType().Name}!");
        }
    }
}

class Dog : Mammal
{
    public Dog(string name, double weight, string livingRegion)
        : base(name, weight, livingRegion) { }

    public override void MakeSound()
    {
        Console.WriteLine("Woof!");
    }

    public override void Eat(Food food)
    {
        if (food is Meat)
        {
            Weight += 0.40 * food.Quantity;
            FoodEaten += food.Quantity;
        }
        else
        {
            Console.WriteLine($"Dog не їсть {food.GetType().Name}!");
        }
    }
}

abstract class Feline : Mammal
{
    public string Breed { get; protected set; }

    protected Feline(string name, double weight, string livingRegion, string breed)
        : base(name, weight, livingRegion)
    {
        Breed = breed;
    }

    public override string ToString()
    {
        return $"{GetType().Name} [{Name}, {Breed}, {Weight}, {LivingRegion}, {FoodEaten}]";
    }
}

class Cat : Feline
{
    public Cat(string name, double weight, string livingRegion, string breed)
        : base(name, weight, livingRegion, breed) { }

    public override void MakeSound()
    {
        Console.WriteLine("Meow");
    }

    public override void Eat(Food food)
    {
        if (food is Vegetable || food is Meat)
        {
            Weight += 0.30 * food.Quantity;
            FoodEaten += food.Quantity;
        }
        else
        {
            Console.WriteLine($"Cat не їсть {food.GetType().Name}!");
        }
    }
}

class Tiger : Feline
{
    public Tiger(string name, double weight, string livingRegion, string breed)
        : base(name, weight, livingRegion, breed) { }

    public override void MakeSound()
    {
        Console.WriteLine("ROAR!!!");
    }

    public override void Eat(Food food)
    {
        if (food is Meat)
        {
            Weight += 1.00 * food.Quantity;
            FoodEaten += food.Quantity;
        }
        else
        {
            Console.WriteLine($"Tiger не їсть {food.GetType().Name}!");
        }
    }
}

class Program
{
    static void Main()
    {
        List<Animal> animals = new List<Animal>();
        Console.WriteLine("Введіть інформацію про тварин та їжу (End для завершення):");
        string input;
        while ((input = Console.ReadLine()) != "End")
        {
            string[] animalData = input.Split(' ');
            string[] foodData = Console.ReadLine().Split(' ');
            string foodType = foodData[0];
            int quantity = int.Parse(foodData[1]);
            Food food = null;
            if (foodType == "Vegetable") food = new Vegetable(quantity);
            else if (foodType == "Fruit") food = new Fruit(quantity);
            else if (foodType == "Meat") food = new Meat(quantity);
            else if (foodType == "Seeds") food = new Seeds(quantity);
            string type = animalData[0];
            string name = animalData[1];
            double weight = double.Parse(animalData[2]);
            Animal animal = null;
            if (type == "Cat") animal = new Cat(name, weight, animalData[3], animalData[4]);
            else if (type == "Tiger") animal = new Tiger(name, weight, animalData[3], animalData[4]);
            else if (type == "Owl") animal = new Owl(name, weight, double.Parse(animalData[3]));
            else if (type == "Hen") animal = new Hen(name, weight, double.Parse(animalData[3]));
            else if (type == "Mouse") animal = new Mouse(name, weight, animalData[3]);
            else if (type == "Dog") animal = new Dog(name, weight, animalData[3]);
            animal.MakeSound();
            animal.Eat(food);
            animals.Add(animal);
        }
        Console.WriteLine();
        foreach (var animal in animals)
        {
            Console.WriteLine(animal);
        }
    }
}
