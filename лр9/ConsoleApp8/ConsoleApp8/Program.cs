using System;
using System.Collections.Generic;

class CustomList<T> where T : IComparable<T>
{
    private List<T> items = new List<T>();

    public void Add(T element)
    {
        items.Add(element);
    }

    public T Remove(int index)
    {
        T element = items[index];
        items.RemoveAt(index);
        return element;
    }

    public bool Contains(T element)
    {
        return items.Contains(element);
    }

    public void Swap(int index1, int index2)
    {
        T temp = items[index1];
        items[index1] = items[index2];
        items[index2] = temp;
    }

    public int CountGreaterThan(T element)
    {
        int count = 0;
        foreach (var item in items)
        {
            if (item.CompareTo(element) > 0)
                count++;
        }
        return count;
    }

    public T Max()
    {
        if (items.Count == 0)
            throw new InvalidOperationException("Список порожній");
        T max = items[0];
        foreach (var item in items)
        {
            if (item.CompareTo(max) > 0)
                max = item;
        }
        return max;
    }

    public T Min()
    {
        if (items.Count == 0)
            throw new InvalidOperationException("Список порожній");
        T min = items[0];
        foreach (var item in items)
        {
            if (item.CompareTo(min) < 0)
                min = item;
        }
        return min;
    }

    public void Print()
    {
        Console.WriteLine("\nЕлементи списку:");
        foreach (var item in items)
            Console.WriteLine(item);
    }
}

class Program
{
    static void Main()
    {
        CustomList<string> list = new CustomList<string>();

        Console.WriteLine("=== Керування списком (тип string) ===");
        Console.WriteLine("Доступні команди:");
        Console.WriteLine("Add <елемент>");
        Console.WriteLine("Remove <індекс>");
        Console.WriteLine("Contains <елемент>");
        Console.WriteLine("Swap <індекс1> <індекс2>");
        Console.WriteLine("Greater <елемент>");
        Console.WriteLine("Max");
        Console.WriteLine("Min");
        Console.WriteLine("Print");
        Console.WriteLine("END — завершити роботу");
        Console.WriteLine("=====================================");

        while (true)
        {
            Console.Write("Введіть команду: ");
            string input = Console.ReadLine();
            if (input == "END")
            {
                Console.WriteLine("Роботу завершено.");
                break;
            }

            string[] parts = input.Split();
            string command = parts[0];

            switch (command)
            {
                case "Add":
                    list.Add(parts[1]);
                    Console.WriteLine($"Додано: {parts[1]}");
                    break;
                case "Remove":
                    list.Remove(int.Parse(parts[1]));
                    Console.WriteLine($"Видалено елемент за індексом {parts[1]}");
                    break;
                case "Contains":
                    Console.WriteLine(list.Contains(parts[1]));
                    break;
                case "Swap":
                    list.Swap(int.Parse(parts[1]), int.Parse(parts[2]));
                    Console.WriteLine("Елементи поміняно місцями.");
                    break;
                case "Greater":
                    Console.WriteLine(list.CountGreaterThan(parts[1]));
                    break;
                case "Max":
                    Console.WriteLine($"Максимальний елемент: {list.Max()}");
                    break;
                case "Min":
                    Console.WriteLine($"Мінімальний елемент: {list.Min()}");
                    break;
                case "Print":
                    list.Print();
                    break;
                default:
                    Console.WriteLine("Невідома команда!");
                    break;
            }
        }
    }
}
