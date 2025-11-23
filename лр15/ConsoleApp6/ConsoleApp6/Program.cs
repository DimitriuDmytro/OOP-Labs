using System;
using System.IO;
using System.IO.Compression;

namespace ZipAndExtract
{
    public class ZipAndExtract
    {
        static void Main()
        {
            string sourceFile = "D:\\ООП\\лр15\\ConsoleApp6\\ConsoleApp6\\copyMe.png";
            string zipFilePath = "D:\\ООП\\лр15\\ConsoleApp6\\ConsoleApp6\\archive.zip";
            string extractDirectory = "D:\\ООП\\лр15\\ConsoleApp6\\ConsoleApp6\\ExtractedFiles";

            CreateZip(sourceFile, zipFilePath);
            ExtractZip(zipFilePath, extractDirectory);
        }

        public static void CreateZip(string sourceFile, string zipFilePath)
        {
            if (!File.Exists(sourceFile))
            {
                Console.WriteLine("Файл для архівування не знайдено.");
                return;
            }

            using (FileStream zipToOpen = new FileStream(zipFilePath, FileMode.Create))
            {
                using (ZipArchive archive = new ZipArchive(zipToOpen, ZipArchiveMode.Create))
                {
                    archive.CreateEntryFromFile(sourceFile, Path.GetFileName(sourceFile));
                }
            }

            Console.WriteLine($"Файл {sourceFile} успішно заархівовано у {zipFilePath}");
        }

        public static void ExtractZip(string zipFilePath, string extractDirectory)
        {
            if (!File.Exists(zipFilePath))
            {
                Console.WriteLine("Zip-файл не знайдено.");
                return;
            }

            if (!Directory.Exists(extractDirectory))
            {
                Directory.CreateDirectory(extractDirectory);
            }

            ZipFile.ExtractToDirectory(zipFilePath, extractDirectory);
            Console.WriteLine($"Zip-файл {zipFilePath} розпаковано в каталог {extractDirectory}");
        }
    }
}
