using System;

class Program
{
    static void Main()
    {
        Console.Write("Введіть число: ");
        int n = int.Parse(Console.ReadLine());

        bool result = (n % 9 == 0) || (n % 11 == 0) || (n % 13 == 0);

        Console.WriteLine(result);
    }
}