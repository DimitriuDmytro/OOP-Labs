using System;

class Box<T> : IComparable<Box<T>> where T : IComparable<T>
{
    public T Value { get; }

    public Box(T value)
    {
        Value = value;
    }

    public int CompareTo(Box<T> other)
    {
        return Value.CompareTo(other.Value);
    }

    public override string ToString()
    {
        return $"{typeof(T)}: {Value}";
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Введіть кількість елементів: ");
        int n = int.Parse(Console.ReadLine());
        Box<double>[] boxes = new Box<double>[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введіть число {i + 1}: ");
            boxes[i] = new Box<double>(double.Parse(Console.ReadLine()));
        }

        Console.Write("Введіть число для порівняння: ");
        Box<double> compareBox = new Box<double>(double.Parse(Console.ReadLine()));

        int count = CountGreaterThan(boxes, compareBox);
        Console.WriteLine($"Результат: {count}");
    }

    static int CountGreaterThan<T>(Box<T>[] boxes, Box<T> element) where T : IComparable<T>
    {
        int count = 0;
        foreach (var box in boxes)
        {
            if (box.CompareTo(element) > 0)
                count++;
        }
        return count;
    }
}
