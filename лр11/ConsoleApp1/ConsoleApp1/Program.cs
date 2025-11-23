using System;
using System.Reflection;

namespace ConsoleApp1
{
    public class Program
    {
        public static void Main()
        {
            Type type = typeof(RichSoilLand);
            FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

            string command;
            while ((command = Console.ReadLine()) != "END")
            {
                foreach (var field in fields)
                {
                    string modifier = field.IsPrivate ? "private" :
                                      field.IsFamily ? "protected" :
                                      field.IsPublic ? "public" : "unknown";

                    if (command == "all" || command == modifier)
                        Console.WriteLine($"{modifier} {field.FieldType.Name} {field.Name}");
                }
            }
        }
    }
}
