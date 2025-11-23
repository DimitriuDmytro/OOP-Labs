using System;

class Program
{
    static void Main()
    {
        Console.Write("Введіть перший ряд слів через пробіл: ");
        string[] arr1 = Console.ReadLine().Split(' ');

        Console.Write("Введіть другий ряд слів через пробіл: ");
        string[] arr2 = Console.ReadLine().Split(' ');

        int minLength = arr1.Length < arr2.Length ? arr1.Length : arr2.Length;

        int leftCount = 0;
        for (int i = 0; i < minLength; i++)
        {
            if (arr1[i] == arr2[i])
                leftCount++;
            else
                break;
        }

        int rightCount = 0;
        for (int i = 0; i < minLength; i++)
        {
            if (arr1[arr1.Length - 1 - i] == arr2[arr2.Length - 1 - i])
                rightCount++;
            else
                break;
        }

        if (leftCount == 0 && rightCount == 0)
        {
            Console.WriteLine("Немає спільних слів зліва та справа");
        }
        else if (leftCount >= rightCount)
        {
            Console.WriteLine("Найбільший спільний кінець є ліворуч:");
            for (int i = 0; i < leftCount; i++)
            {
                Console.WriteLine(arr1[i]);
            }
        }
        else
        {
            Console.WriteLine("Найбільший спільний кінець є праворуч:");
            for (int i = arr1.Length - rightCount; i < arr1.Length; i++)
            {
                Console.WriteLine(arr1[i]);
            }
        }
    }
}
