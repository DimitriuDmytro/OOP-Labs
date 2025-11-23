using System;
using System.IO;
using System.Linq;

namespace LineNumbers
{
    public class LineNumbers
    {
        static void Main()
        {
            string inputFile = "D:\\ООП\\лр15\\ConsoleApp2\\ConsoleApp2\\text.txt";
            string outputFile = "D:\\ООП\\лр15\\ConsoleApp2\\ConsoleApp2\\output.txt";

            string[] lines = File.ReadAllLines(inputFile);

            using (StreamWriter writer = new StreamWriter(outputFile))
            {
                int lineNumber = 1;

                foreach (string line in lines)
                {
                    int letters = line.Count(char.IsLetter);
                    int punctuation = line.Count(char.IsPunctuation);

                    writer.WriteLine($"Line {lineNumber}: {line} ({letters})({punctuation})");

                    lineNumber++;
                }
            }
        }
    }
}
