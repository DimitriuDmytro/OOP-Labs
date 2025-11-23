using System;
using System.Collections;
using System.Collections.Generic;

class ListyIterator<T> : IEnumerable<T>
{
    private List<T> items;
    private int index;

    public ListyIterator(IEnumerable<T> collection)
    {
        items = new List<T>(collection);
        index = 0;
    }

    public bool Move()
    {
        if (HasNext())
        {
            index++;
            return true;
        }
        return false;
    }

    public bool HasNext()
    {
        return index < items.Count - 1;
    }

    public void Print()
    {
        if (items.Count == 0)
        {
            throw new InvalidOperationException("Помилка: колекція порожня!");
        }
        Console.WriteLine($"Поточний елемент: {items[index]}");
    }

    public IEnumerator<T> GetEnumerator()
    {
        foreach (var item in items)
        {
            yield return item;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public void PrintAll()
    {
        if (items.Count == 0)
        {
            throw new InvalidOperationException("Помилка: колекція порожня!");
        }
        Console.WriteLine(string.Join(" ", items));
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== Програма 'ListyIterator з підтримкою IEnumerable' ===");
        Console.WriteLine("Спочатку створіть ітератор командою Create:");
        Console.WriteLine("Приклад: Create 1 2 3 або Create (для порожньої колекції)");
        Console.Write("Введіть команду: ");

        string input = Console.ReadLine();
        var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        ListyIterator<string> iterator;

        if (parts.Length > 1)
        {
            iterator = new ListyIterator<string>(parts[1..]);
        }
        else
        {
            iterator = new ListyIterator<string>(new List<string>());
        }

        Console.WriteLine("Тепер ви можете вводити команди:");
        Console.WriteLine("Доступні команди:");
        Console.WriteLine("  Move     — перейти до наступного елемента");
        Console.WriteLine("  HasNext  — перевірити, чи є наступний елемент");
        Console.WriteLine("  Print    — вивести поточний елемент");
        Console.WriteLine("  PrintAll — вивести всі елементи через пробіл");
        Console.WriteLine("  END      — завершити роботу програми");
        Console.WriteLine("=========================================\n");

        while (true)
        {
            Console.Write("Введіть команду: ");
            string command = Console.ReadLine();

            if (command == "END")
            {
                Console.WriteLine("Роботу програми завершено!");
                break;
            }

            try
            {
                switch (command)
                {
                    case "Move":
                        Console.WriteLine($"Результат: {iterator.Move()}");
                        break;
                    case "HasNext":
                        Console.WriteLine($"Результат: {iterator.HasNext()}");
                        break;
                    case "Print":
                        iterator.Print();
                        break;
                    case "PrintAll":
                        iterator.PrintAll();
                        break;
                    default:
                        Console.WriteLine("Невідома команда! Спробуйте ще раз.");
                        break;
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}