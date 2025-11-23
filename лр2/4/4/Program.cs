using System;

class Program
{
    static void Main()
    {
        Console.Write("Введіть число n (щоб знайти всі прості числа до n): ");
        int n = int.Parse(Console.ReadLine());

        bool[] primes = new bool[n + 1];
        for (int i = 0; i <= n; i++)
        {
            primes[i] = true;
        }
        primes[0] = false;
        primes[1] = false;

        Console.WriteLine("Прості числа до " + n + ":");
        for (int i = 2; i <= n; i++)
        {
            if (primes[i])
            {
                Console.Write(i + " ");
                for (int j = i * 2; j <= n; j += i)
                {
                    primes[j] = false;
                }
            }
        }
        Console.WriteLine();
    }
}
