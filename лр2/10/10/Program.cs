using System;

class Program
{
    static void Main()
    {
        Console.Write("Введіть числа масиву через пробіл: ");
        string[] input = Console.ReadLine().Split(' ');
        int[] array = new int[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            array[i] = int.Parse(input[i]);
        }

        Console.Write("Введіть різницю (позитивне число): ");
        int difference = int.Parse(Console.ReadLine());

        if (difference < 0)
        {
            Console.WriteLine("Різниця не може бути від’ємною.");
        }
        else
        {
            int count = 0;
            for (int i = 0; i < array.Length; i++)
            {
                for (int j = i + 1; j < array.Length; j++)
                {
                    if (Math.Abs(array[i] - array[j]) == difference)
                    {
                        count++;
                    }
                }
            }
            Console.WriteLine($"Кількість пар з різницею {difference}: {count}");
        }
    }
}
