using System;

class WeekDays
{
    static void Main()
    {
        Console.Write("Введіть число (1-7): ");
        int d;
        bool ok = int.TryParse(Console.ReadLine(), out d);

        string day;
        switch (d)
        {
            case 1: day = "Monday"; break;
            case 2: day = "Tuesday"; break;
            case 3: day = "Wednesday"; break;
            case 4: day = "Thursday"; break;
            case 5: day = "Friday"; break;
            case 6: day = "Saturday"; break;
            case 7: day = "Sunday"; break;
            default: day = "не дійсний"; break;
        }

        Console.WriteLine("Результат: " + day);
    }
}