using System;

public class Dough
{
    private string flourType;
    private string bakingTechnique;
    private double weight;

    public Dough(string flourType, string bakingTechnique, double weight)
    {
        this.FlourType = flourType;
        this.BakingTechnique = bakingTechnique;
        this.Weight = weight;
    }

    public string FlourType
    {
        get { return flourType; }
        private set
        {
            if (value != "White" && value != "Wholegrain")
                throw new ArgumentException("Невірний тип борошна.");
            flourType = value;
        }
    }

    public string BakingTechnique
    {
        get { return bakingTechnique; }
        private set
        {
            if (value != "Crispy" && value != "Chewy" && value != "Homemade")
                throw new ArgumentException("Невірна техніка випікання.");
            bakingTechnique = value;
        }
    }

    public double Weight
    {
        get { return weight; }
        private set
        {
            if (value < 1 || value > 200)
                throw new ArgumentException("Вага тіста повинна бути в діапазоні [1..200].");
            weight = value;
        }
    }

    public double CalculateCalories()
    {
        double flourModifier = (FlourType == "White") ? 1.5 : 1.0;
        double techniqueModifier = (BakingTechnique == "Crispy") ? 0.9 :
                                   (BakingTechnique == "Chewy") ? 1.1 : 1.0;
        return (2 * Weight) * flourModifier * techniqueModifier;
    }
}

public class Topping
{
    private string type;
    private double weight;

    public Topping(string type, double weight)
    {
        this.Type = type;
        this.Weight = weight;
    }

    public string Type
    {
        get { return type; }
        private set
        {
            string[] valid = { "Meat", "Veggies", "Cheese", "Sauce" };
            bool isValid = false;
            foreach (string t in valid)
            {
                if (t == value)
                {
                    isValid = true;
                    break;
                }
            }
            if (!isValid)
                throw new ArgumentException($"Неможливо додати {value} як начинку для піци.");
            type = value;
        }
    }

    public double Weight
    {
        get { return weight; }
        private set
        {
            if (value < 1 || value > 50)
                throw new ArgumentException($"Вага {Type} повинна бути в діапазоні [1..50].");
            weight = value;
        }
    }

    public double CalculateCalories()
    {
        double modifier = (Type == "Meat") ? 1.2 :
                          (Type == "Veggies") ? 0.8 :
                          (Type == "Cheese") ? 1.1 : 0.9;
        return (2 * Weight) * modifier;
    }
}

public class Pizza
{
    private string name;
    private Dough dough;
    private Topping[] toppings;
    private int toppingCount;

    public Pizza(string name)
    {
        this.Name = name;
        this.toppings = new Topping[10];
        this.toppingCount = 0;
    }

    public string Name
    {
        get { return name; }
        private set
        {
            if (string.IsNullOrEmpty(value) || value.Length > 15)
                throw new ArgumentException("Назва піци повинна містити від 1 до 15 символів.");
            name = value;
        }
    }

    public void SetDough(Dough dough)
    {
        this.dough = dough;
    }

    public void AddTopping(Topping topping)
    {
        if (toppingCount >= 10)
            throw new ArgumentException("Кількість начинок повинна бути в діапазоні [0..10].");
        toppings[toppingCount++] = topping;
    }

    public double TotalCalories()
    {
        double total = dough.CalculateCalories();
        for (int i = 0; i < toppingCount; i++)
        {
            total += toppings[i].CalculateCalories();
        }
        return total;
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            Console.WriteLine("Введіть назву піци (наприклад: Pizza Meatless):");
            string[] pizzaInput = Console.ReadLine().Split(' ');
            string pizzaName = pizzaInput[1];
            Pizza pizza = new Pizza(pizzaName);

            Console.WriteLine("Введіть тісто (наприклад: Dough White Chewy 100):");
            string[] doughInput = Console.ReadLine().Split(' ');
            Dough dough = new Dough(doughInput[1], doughInput[2], double.Parse(doughInput[3]));
            pizza.SetDough(dough);
            Console.WriteLine($"Калорійність тіста: {dough.CalculateCalories():F2}");

            while (true)
            {
                Console.WriteLine("Введіть начинку (наприклад: Topping Cheese 50) або END для завершення:");
                string input = Console.ReadLine();
                if (input.ToUpper() == "END") break;

                string[] toppingInput = input.Split(' ');
                Topping topping = new Topping(toppingInput[1], double.Parse(toppingInput[2]));
                pizza.AddTopping(topping);
                Console.WriteLine($"Калорійність начинки: {topping.CalculateCalories():F2}");
            }

            Console.WriteLine($"{pizzaName} - загальна калорійність: {pizza.TotalCalories():F2} Ккал.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }
}
