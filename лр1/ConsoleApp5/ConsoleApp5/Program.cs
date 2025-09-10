using System;

class abc
{
    static void Main()
    {
        Console.WriteLine("Введіть а: ");
        int a = int.Parse(Console.ReadLine());
        Console.WriteLine("Введіть b: ");
        int b = int.Parse(Console.ReadLine());
        Console.WriteLine("Введіть c: ");
        int c = int.Parse(Console.ReadLine());

        double average = (a + b + c) / 3;

        Console.WriteLine("Середнє: " + average);
    }
}