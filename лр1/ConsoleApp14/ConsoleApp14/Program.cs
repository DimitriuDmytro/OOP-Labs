using System;

class Faktorial
{
    static void Main()
    {
        Console.Write("Введіть число n: ");
        int n = int.Parse(Console.ReadLine());

        int factorial = 1;

        for (int i = 2; i <= n; i++)
        {
            factorial = factorial * i;
        }

        Console.WriteLine("Факторіал числа " + n + " = " + factorial);
    }
}