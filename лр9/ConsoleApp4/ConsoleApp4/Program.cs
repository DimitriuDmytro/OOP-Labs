using System;

class Program
{
    static void Main()
    {
        Console.Write("Введіть кількість рядків: ");
        int n = int.Parse(Console.ReadLine());
        string[] items = new string[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введіть рядок {i + 1}: ");
            items[i] = Console.ReadLine();
        }
        Console.Write("Введіть два індекси для обміну (через пробіл): ");
        string[] parts = Console.ReadLine().Split();
        int first = int.Parse(parts[0]);
        int second = int.Parse(parts[1]);
        Swap(items, first, second);
        Console.WriteLine("\nРезультат:");
        foreach (var item in items)
            Console.WriteLine($"{item.GetType()}: {item}");
    }

    static void Swap<T>(T[] array, int first, int second)
    {
        T temp = array[first];
        array[first] = array[second];
        array[second] = temp;
    }
}
