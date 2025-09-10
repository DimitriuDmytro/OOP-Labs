using System;

class Last
{
    static void Main()
    {
        Console.Write("Введіть число n: ");
        int n = int.Parse(Console.ReadLine());

        int lastDigit = n % 10;

        Console.WriteLine("Остання цифра = " + lastDigit);
    }
}