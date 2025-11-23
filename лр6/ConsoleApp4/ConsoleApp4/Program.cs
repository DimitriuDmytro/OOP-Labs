using System;

abstract class Food
{
    public abstract int HappinessPoints { get; }
}

class Cram : Food { public override int HappinessPoints => 2; }
class Lembas : Food { public override int HappinessPoints => 3; }
class Apple : Food { public override int HappinessPoints => 1; }
class Melon : Food { public override int HappinessPoints => 1; }
class HoneyCake : Food { public override int HappinessPoints => 5; }
class Mushrooms : Food { public override int HappinessPoints => -10; }
class UnknownFood : Food { public override int HappinessPoints => -1; }

class FoodFactory
{
    public static Food CreateFood(string name)
    {
        name = name.ToLower();
        if (name == "cram") return new Cram();
        if (name == "lem" || name == "lembas") return new Lembas();
        if (name == "apple") return new Apple();
        if (name == "melon") return new Melon();
        if (name == "honeycake") return new HoneyCake();
        if (name == "mushrooms") return new Mushrooms();
        return new UnknownFood();
    }
}

abstract class Mood
{
    public abstract string Name { get; }
}

class Angry : Mood { public override string Name => "Angry"; }
class Sad : Mood { public override string Name => "Sad"; }
class Happy : Mood { public override string Name => "Happy"; }
class JavaScript : Mood { public override string Name => "JavaScript"; } 
class Bliss : Mood { public override string Name => "Bliss"; }

class MoodFactory
{
    public static Mood GetMood(int points)
    {
        if (points < -5) return new Angry();
        if (points >= -5 && points <= 0) return new Sad();
        if (points >= 1 && points <= 15) return new Happy();
        return new Bliss();
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть продукти, які з'їв Гендальф (через пробіл):");
        string input = Console.ReadLine();
        string[] foods = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        int totalHappiness = 0;
        foreach (string food in foods)
        {
            Food f = FoodFactory.CreateFood(food);
            totalHappiness += f.HappinessPoints;
        }

        Mood mood = MoodFactory.GetMood(totalHappiness);

        Console.WriteLine(totalHappiness);
        Console.WriteLine(mood.Name);
    }
}
