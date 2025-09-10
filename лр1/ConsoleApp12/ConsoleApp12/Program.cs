using System;

class Program
{
    static void Main()
    {
        Console.Write("Введіть число a: ");
        double a = double.Parse(Console.ReadLine());
        Console.Write("Введіть число b: ");
        double b = double.Parse(Console.ReadLine());
        Console.Write("Введіть число c: ");
        double c = double.Parse(Console.ReadLine());

        int negativeCount = 0;
        if (a < 0) negativeCount++;
        if (b < 0) negativeCount++;
        if (c < 0) negativeCount++;

        string result;
        if (a == 0 || b == 0 || c == 0)
            result = "Добуток = 0";
        else if (negativeCount % 2 == 0)
            result = "Позитивний";
        else
            result = "Негативний";

        Console.WriteLine("Знак добутку: " + result);
    }
}