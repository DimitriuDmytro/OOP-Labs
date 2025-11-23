using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть сили каменів:");

        var gems = Console.ReadLine()
            .Split()
            .Select(int.Parse)
            .ToArray();

        var excluded = new HashSet<int>();
        var history = new Dictionary<string, List<int>>();

        Console.WriteLine("Команди: Exclude;..   Reverse;..   Завершення: Forge");

        while (true)
        {
            Console.Write("Введіть команду: ");
            string line = Console.ReadLine();

            if (line == "Forge")
                break;

            var parts = line.Split(';');
            string cmd = parts[0];
            string type = parts[1];
            int param = int.Parse(parts[2]);

            string key = $"{type};{param}";

            Func<int, int, bool> pred = type switch
            {
                "Sum Left" => (i, p) =>
                {
                    int left = i == 0 ? 0 : gems[i - 1];
                    return left + gems[i] == p;
                }
                ,

                "Sum Right" => (i, p) =>
                {
                    int right = i == gems.Length - 1 ? 0 : gems[i + 1];
                    return right + gems[i] == p;
                }
                ,

                "Sum Left Right" => (i, p) =>
                {
                    int left = i == 0 ? 0 : gems[i - 1];
                    int right = i == gems.Length - 1 ? 0 : gems[i + 1];
                    return left + gems[i] + right == p;
                }
                ,

                _ => null
            };

            if (cmd == "Exclude")
            {
                history[key] = new List<int>();

                for (int i = 0; i < gems.Length; i++)
                {
                    if (pred(i, param))
                    {
                        excluded.Add(i);
                        history[key].Add(i);
                    }
                }
            }
            else if (cmd == "Reverse")
            {
                if (history.ContainsKey(key))
                {
                    foreach (var i in history[key])
                        excluded.Remove(i);

                    history.Remove(key);
                }
            }
        }

        Console.WriteLine("Результат:");
        Console.WriteLine(string.Join(" ",
            gems.Where((value, i) => !excluded.Contains(i))));
    }
}
