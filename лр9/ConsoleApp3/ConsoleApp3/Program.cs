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
        Console.WriteLine("Введіть кількість чисел:");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Введіть число {i + 1}:");
            int input = int.Parse(Console.ReadLine());
            Box<int> intBox = new Box<int>(input);
            Console.WriteLine(intBox);
        }
    }
}
