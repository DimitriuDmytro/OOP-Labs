using System;
using System.IO;
using System.Linq;

namespace ConsoleApp5
{
    public class DirectoryFileReport
    {
        public static void GenerateReport()
        {
            string directoryPath = "D:\\ООП\\лр15\\ConsoleApp5\\ConsoleApp5";
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string reportPath = Path.Combine(desktopPath, "report.txt");

            if (!Directory.Exists(directoryPath))
            {
                Console.WriteLine("Каталог не знайдено.");
                return;
            }

            string[] files = Directory.GetFiles(directoryPath);
            var groupedFiles = files
                .Select(f => new FileInfo(f))
                .GroupBy(f => f.Extension.ToLower())
                .ToList();

            var sortedGroups = groupedFiles
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key)
                .ToList();

            using (StreamWriter writer = new StreamWriter(reportPath))
            {
                foreach (var group in sortedGroups)
                {
                    writer.WriteLine(group.Key);
                    var sortedFiles = group.OrderBy(f => f.Length);

                    foreach (var file in sortedFiles)
                    {
                        double sizeInKb = file.Length / 1024.0;
                        writer.WriteLine($"--{file.Name} - {sizeInKb:F3}kb");
                    }
                }
            }

            Console.WriteLine($"Звіт збережено у {reportPath}");
        }
    }
}
