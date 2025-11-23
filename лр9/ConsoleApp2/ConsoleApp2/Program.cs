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
        Console.WriteLine("Введіть кількість рядків:");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Введіть рядок {i + 1}:");
            string input = Console.ReadLine();
            Box<string> stringBox = new Box<string>(input);
            Console.WriteLine(stringBox);
        }
    }
}
