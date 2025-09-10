using System;

class Low20
{
    static void Main()
    {
        Console.Write("Введіть число: ");
        int n = int.Parse(Console.ReadLine());

        bool result = (n > 20) && (n % 2 == 1);

        Console.WriteLine(result);
    }
}