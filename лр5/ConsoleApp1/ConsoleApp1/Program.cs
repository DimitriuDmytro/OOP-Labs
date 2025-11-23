using System;

namespace AnimalFarm
{
    public class Chicken
    {
        private string name;
        private int age;

        public Chicken(string name, int age)
        {
            this.Name = name;
            this.Age = age;
        }

        private string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Ім'я не може бути порожнім.");
                }
                name = value;
            }
        }

        private int Age
        {
            get => age;
            set
            {
                if (value < 0 || value > 15)
                {
                    throw new ArgumentException("Вік повинен бути в межах від 0 до 15.");
                }
                age = value;
            }
        }

        private double CalculateProductPerDay()
        {
            if (age < 6)
                return 2;
            else if (age < 12)
                return 1;
            else
                return 0.75;
        }

        public double ProductPerDay => this.CalculateProductPerDay();

        public override string ToString()
        {
            return $"Курка {this.Name} (вік {this.Age}) може виробляти {this.ProductPerDay} яєць на день.";
        }
    }

    public class Program
    {
        public static void Main()
        {
            try
            {
                Console.Write("Введіть ім'я курки: ");
                string name = Console.ReadLine();

                Console.Write("Введіть вік курки: ");
                int age = int.Parse(Console.ReadLine());

                Chicken chicken = new Chicken(name, age);
                Console.WriteLine(chicken);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (FormatException)
            {
                Console.WriteLine("Будь ласка, введіть число для віку.");
            }
        }
    }
}
