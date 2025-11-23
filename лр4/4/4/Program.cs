using System;

class Item
{
    public string Name;
    public string Type;
    public long Amount;
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть місткість мішка:");
        long capacity = long.Parse(Console.ReadLine());

        Console.WriteLine("Введіть предмети у форматі: <назва> <кількість> (через пробіл).");
        Console.WriteLine("Приклад: Gold 100 GemStone 50 USD 200");
        string[] input = Console.ReadLine().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        Item[] items = new Item[input.Length / 2];
        int itemCount = 0;

        for (int i = 0; i < input.Length; i += 2)
        {
            string name = input[i];
            long amount = long.Parse(input[i + 1]);
            string type = "";

            if (name.Length == 3)
            {
                type = "Cash";
            }
            else if (name.ToLower().EndsWith("gem"))
            {
                type = "Gem";
            }
            else if (name.ToLower() == "gold")
            {
                type = "Gold";
            }

            if (type == "")
                continue;

            items[itemCount] = new Item() { Name = name, Type = type, Amount = amount };
            itemCount++;
        }

        long totalGold = 0;
        long totalGems = 0;
        long totalCash = 0;
        long usedCapacity = 0;

        Item[] result = new Item[itemCount];
        int resultCount = 0;

        for (int i = 0; i < itemCount; i++)
        {
            Item current = items[i];

            if (usedCapacity + current.Amount > capacity)
                continue;

            if (current.Type == "Gem")
            {
                if (totalGems + current.Amount > totalGold)
                    continue;
            }
            else if (current.Type == "Cash")
            {
                if (totalCash + current.Amount > totalGems)
                    continue;
            }

            result[resultCount] = current;
            resultCount++;

            usedCapacity += current.Amount;

            if (current.Type == "Gold") totalGold += current.Amount;
            else if (current.Type == "Gem") totalGems += current.Amount;
            else if (current.Type == "Cash") totalCash += current.Amount;
        }

        PrintCategory("Gold", result, resultCount);
        PrintCategory("Gem", result, resultCount);
        PrintCategory("Cash", result, resultCount);
    }

    static void PrintCategory(string type, Item[] result, int count)
    {
        long total = 0;
        for (int i = 0; i < count; i++)
        {
            if (result[i].Type == type)
            {
                total += result[i].Amount;
            }
        }

        if (total == 0)
            return;

        Console.WriteLine("<" + type + "> $" + total);

        for (int i = 0; i < count; i++)
        {
            if (result[i].Type == type)
            {
                Console.WriteLine("##" + result[i].Name + " - " + result[i].Amount);
            }
        }
    }
}
