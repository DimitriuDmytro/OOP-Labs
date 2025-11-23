using System;
using System.IO;

namespace EvenLines
{
    public class EvenLines
    {
        static void Main()
        {
            string inputFile = @"D:\\ООП\\лр15\\ConsoleApp1\\ConsoleApp1\\text.txt";

            using (StreamReader reader = new StreamReader(inputFile))
            {
                int lineIndex = 0;

                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();

                    if (lineIndex % 2 == 0)
                    {
                        char[] symbols = { '-', ',', '.', '!', '?' };

                        foreach (char symbol in symbols)
                        {
                            line = line.Replace(symbol, '@');
                        }

                        string[] words = line.Split(" ", StringSplitOptions.RemoveEmptyEntries);
                        Array.Reverse(words);

                        string result = string.Join(" ", words);

                        Console.WriteLine(result);
                    }

                    lineIndex++;
                }
            }
        }
    }
}
