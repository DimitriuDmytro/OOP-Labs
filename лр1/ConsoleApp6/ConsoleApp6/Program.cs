using System;

class Plosha
{
    static void Main()
    {
        Console.Write("Введіть a: ");
        double a = double.Parse(Console.ReadLine());
        Console.Write("Введіть b: ");
        double b = double.Parse(Console.ReadLine());
        Console.Write("Введіть h: ");
        double h = double.Parse(Console.ReadLine());

        double area = (a + b) / 2 * h;

        Console.WriteLine("Площа трапеції = " + area);
    }
}