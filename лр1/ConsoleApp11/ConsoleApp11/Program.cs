using System;

class Max
{
    static void Main()
    {
        Console.Write("Введіть число a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Введіть число b: ");
        int b = int.Parse(Console.ReadLine());
        Console.Write("Введіть число c: ");
        int c = int.Parse(Console.ReadLine());

        int max = a;
        if (b > max) max = b;
        if (c > max) max = c;

        Console.WriteLine("Максимальне число: " + max);
    }
}