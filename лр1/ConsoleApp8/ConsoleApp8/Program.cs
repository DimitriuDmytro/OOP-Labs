using System;

class Program
{
    static void Main()
    {
        Console.Write("Введіть число: ");
        int number = int.Parse(Console.ReadLine());

        Console.Write("Введіть n (позицію з правого краю): ");
        int n = int.Parse(Console.ReadLine());

        int nDigit;
        string result;

        if (n <= number.ToString().Length)
        {
            nDigit = (number / (int)Math.Pow(10, n - 1)) % 10;
            result = nDigit.ToString();
        }
        else
        {
            result = "-";
        }

        Console.WriteLine(result);
    }
}