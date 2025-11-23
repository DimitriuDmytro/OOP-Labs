using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        var orders = new List<(string Company, int Amount, string Product)>();

        for (int i = 0; i < n; i++)
        {
            var parts = Console.ReadLine()
                .Trim('|')
                .Split(" - ", StringSplitOptions.RemoveEmptyEntries);

            string company = parts[0].Trim();
            int amount = int.Parse(parts[1]);
            string product = parts[2].Trim();

            orders.Add((company, amount, product));
        }

        var grouped = orders
            .GroupBy(o => o.Company)
            .OrderBy(g => g.Key)
            .Select(g =>
            {
                var products = g
                    .GroupBy(p => p.Product)
                    .Select(p => $"{p.Key}-{p.Sum(x => x.Amount)}");
                return $"{g.Key}: {string.Join(", ", products)}";
            });

        foreach (var line in grouped)
            Console.WriteLine(line);
    }
}
