using System;

class Program
{
    static void Main()
    {
        Console.Write("Введіть кількість чисел: ");
        int n = int.Parse(Console.ReadLine());
        int[] items = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введіть число {i + 1}: ");
            items[i] = int.Parse(Console.ReadLine());
        }
        Console.Write("Введіть два індекси для обміну (через пробіл): ");
        string[] parts = Console.ReadLine().Split();
        int first = int.Parse(parts[0]);
        int second = int.Parse(parts[1]);
        Swap(items, first, second);
        Console.WriteLine("Результат:");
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
