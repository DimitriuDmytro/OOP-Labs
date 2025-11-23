using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace WordCount
{
    public class WordCount
    {
        static void Main()
        {
            string wordsFile = "D:\\ООП\\лр15\\ConsoleApp3\\ConsoleApp3\\words.txt";
            string textFile = "D:\\ООП\\лр15\\ConsoleApp3\\ConsoleApp3\\text.txt";
            string outputFile = "D:\\ООП\\лр15\\ConsoleApp3\\ConsoleApp3\\actualResult.txt";

            string[] words = File.ReadAllLines(wordsFile);
            string text = File.ReadAllText(textFile).ToLower();

            Dictionary<string, int> wordCounts = new Dictionary<string, int>();

            foreach (string word in words)
            {
                string w = word.Trim().ToLower();
                if (!wordCounts.ContainsKey(w))
                    wordCounts[w] = 0;

                int count = text.Split(new char[] { ' ', ',', '.', '!', '?', '-', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                                .Count(x => x.ToLower() == w);

                wordCounts[w] = count;
            }

            var sorted = wordCounts
                .OrderByDescending(x => x.Value)
                .ThenBy(x => x.Key);

            using (StreamWriter writer = new StreamWriter(outputFile))
            {
                foreach (var pair in sorted)
                {
                    writer.WriteLine($"{pair.Key} - {pair.Value}");
                }
            }
        }
    }
}
