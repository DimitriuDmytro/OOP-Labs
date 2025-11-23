using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

class CustomList<T> : IEnumerable<T> where T : IComparable<T>
{
    private List<T> items = new List<T>();

    public void Add(T element)
    {
        items.Add(element);
        Console.WriteLine($"Елемент \"{element}\" додано.");
    }

    public void Remove(int index)
    {
        if (index >= 0 && index < items.Count)
        {
            T removed = items[index];
            items.RemoveAt(index);
            Console.WriteLine($"Елемент \"{removed}\" видалено.");
        }
        else
        {
            Console.WriteLine("Неправильний індекс.");
        }
    }

    public void Swap(int index1, int index2)
    {
        if (index1 >= 0 && index1 < items.Count && index2 >= 0 && index2 < items.Count)
        {
            T temp = items[index1];
            items[index1] = items[index2];
            items[index2] = temp;
            Console.WriteLine($"Елементи на позиціях {index1} і {index2} поміняні місцями.");
        }
        else
        {
            Console.WriteLine("Неправильний індекс.");
        }
    }

    public int CountGreaterThan(T element)
    {
        return items.Count(x => x.CompareTo(element) > 0);
    }

    public T Max()
    {
        return items.Max();
    }

    public T Min()
    {
        return items.Min();
    }

    public void Print()
    {
        foreach (var item in this)
        {
            Console.WriteLine(item);
        }
    }

    public List<T> GetItems()
    {
        return items;
    }

    public IEnumerator<T> GetEnumerator()
    {
        foreach (var item in items)
            yield return item;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

class Program
{
    static void Main()
    {
        var customList = new CustomList<string>();

        while (true)
        {
            Console.Write("Введіть команду (Add, Remove, Swap, Max, Min, Greater, Print, END): ");
            string command = Console.ReadLine();
            if (command == "END")
            {
                Console.WriteLine("Програма завершена.");
                break;
            }

            string[] parts = command.Split(' ', 3);
            string action = parts[0];

            switch (action)
            {
                case "Add":
                    if (parts.Length > 1)
                        customList.Add(parts[1]);
                    break;
                case "Remove":
                    if (parts.Length > 1 && int.TryParse(parts[1], out int index))
                        customList.Remove(index);
                    break;
                case "Swap":
                    if (parts.Length > 2 &&
                        int.TryParse(parts[1], out int index1) &&
                        int.TryParse(parts[2], out int index2))
                        customList.Swap(index1, index2);
                    break;
                case "Max":
                    Console.WriteLine(customList.Max());
                    break;
                case "Min":
                    Console.WriteLine(customList.Min());
                    break;
                case "Greater":
                    if (parts.Length > 1)
                        Console.WriteLine(customList.CountGreaterThan(parts[1]));
                    break;
                case "Print":
                    customList.Print();
                    break;
                default:
                    Console.WriteLine("Невідома команда.");
                    break;
            }
        }
    }
}
