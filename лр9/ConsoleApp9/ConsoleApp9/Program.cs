using System;
using System.Collections.Generic;

class CustomList<T> where T : IComparable<T>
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

    public void Print()
    {
        if (items.Count == 0)
        {
            Console.WriteLine("Список порожній.");
        }
        else
        {
            foreach (var item in items)
            {
                Console.WriteLine(item);
            }
        }
    }

    public List<T> GetItems()
    {
        return items;
    }
}

class Sorter
{
    public static void Sort<T>(CustomList<T> list) where T : IComparable<T>
    {
        list.GetItems().Sort();
        Console.WriteLine("Список відсортовано.");
    }
}

class Program
{
    static void Main()
    {
        var customList = new CustomList<string>();

        while (true)
        {
            Console.Write("Введіть команду (Add, Remove, Print, Sort, END): ");
            string command = Console.ReadLine();
            if (command == "END")
            {
                Console.WriteLine("Програма завершена.");
                break;
            }

            string[] parts = command.Split(' ', 2);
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
                case "Print":
                    customList.Print();
                    break;
                case "Sort":
                    Sorter.Sort(customList);
                    break;
                default:
                    Console.WriteLine("Невідома команда.");
                    break;
            }
        }
    }
}
