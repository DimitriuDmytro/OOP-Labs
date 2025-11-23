using System;

class Program
{
    static void Main()
    {
        Console.Write("Введіть числа масиву через пробіл (від 0 до 65535): ");
        string[] input = Console.ReadLine().Split(' ');
        const int maxVal = 65535;
        const int minVal = 0;

        int[] arr = new int[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            arr[i] = int.Parse(input[i]);

            if (arr[i] < minVal || arr[i] > maxVal)
            {
                Console.WriteLine($"Невірне число (допустимі значення від {minVal} до {maxVal}).");
                return;
            }
        }

        int[] arr2 = new int[maxVal + 1];
        int max = 0;
        int mostFreq = -1;

        for (int i = 0; i < arr.Length; i++)
        {
            int num = arr[i];
            arr2[num]++;
            if (arr2[num] > max)
            {
                max = arr2[num];
                mostFreq = num;
            }
        }

        Console.WriteLine($"Число {mostFreq} зустрічається найчастіше і повторюється {max} разів.");
    }
}
