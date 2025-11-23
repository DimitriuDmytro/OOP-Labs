using System;

public class Box<T>
{
    private T value;

    public Box(T value)
    {
        this.value = value;
    }

    public override string ToString()
    {
        return $"{value.GetType().FullName}: {value}";
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть ціле число:");
        int intInput = int.Parse(Console.ReadLine());
        Box<int> intBox = new Box<int>(intInput);
        Console.WriteLine(intBox);

        Console.WriteLine("Введіть рядок:");
        string stringInput = Console.ReadLine();
        Box<string> stringBox = new Box<string>(stringInput);
        Console.WriteLine(stringBox);
    }
}
