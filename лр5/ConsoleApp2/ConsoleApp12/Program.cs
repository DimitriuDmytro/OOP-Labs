using System;

namespace ShoppingSpree
{
    public class Product
    {
        private string name;
        private decimal cost;

        public Product(string name, decimal cost)
        {
            this.Name = name;
            this.Cost = cost;
        }

        public string Name
        {
            get { return name; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ім'я не може бути порожнім");
                name = value;
            }
        }

        public decimal Cost
        {
            get { return cost; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Гроші не можуть бути від'ємними");
                cost = value;
            }
        }
    }

    public class Person
    {
        private string name;
        private decimal money;
        private Product[] bag;
        private int bagCount;

        public Person(string name, decimal money)
        {
            this.Name = name;
            this.Money = money;
            this.bag = new Product[100];
            this.bagCount = 0;
        }

        public string Name
        {
            get { return name; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ім'я не може бути порожнім");
                name = value;
            }
        }

        public decimal Money
        {
            get { return money; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Гроші не можуть бути від'ємними");
                money = value;
            }
        }

        public void BuyProduct(Product product)
        {
            if (this.Money >= product.Cost)
            {
                this.Money -= product.Cost;
                this.bag[this.bagCount++] = product;
                Console.WriteLine($"{this.Name} bought {product.Name}");
            }
            else
            {
                Console.WriteLine($"{this.Name} can't afford {product.Name}");
            }
        }

        public void PrintBag()
        {
            if (bagCount == 0)
            {
                Console.WriteLine($"{this.Name} - Nothing bought");
            }
            else
            {
                Console.Write($"{this.Name} - ");
                for (int i = 0; i < bagCount; i++)
                {
                    Console.Write(bag[i].Name);
                    if (i < bagCount - 1) Console.Write(", ");
                }
                Console.WriteLine();
            }
        }
    }

    public class Program
    {
        public static void Main()
        {
            try
            {
                Console.Write("Введіть людей (наприклад: Pesho=11;Gosho=4): ");
                string[] peopleInput = Console.ReadLine().Split(';');
                Person[] people = new Person[peopleInput.Length];

                for (int i = 0; i < peopleInput.Length; i++)
                {
                    string[] parts = peopleInput[i].Split('=');
                    string name = parts[0];
                    decimal money = decimal.Parse(parts[1]);
                    people[i] = new Person(name, money);
                }

                Console.Write("Введіть товари (наприклад: Bread=10;Milk=2): ");
                string[] productsInput = Console.ReadLine().Split(';');
                Product[] products = new Product[productsInput.Length];

                for (int i = 0; i < productsInput.Length; i++)
                {
                    string[] parts = productsInput[i].Split('=');
                    string name = parts[0];
                    decimal cost = decimal.Parse(parts[1]);
                    products[i] = new Product(name, cost);
                }

                Console.WriteLine("Вводьте покупки у форматі: <ім'я> <товар>. Для завершення введіть END.");

                while (true)
                {
                    string command = Console.ReadLine();
                    if (command == "END") break;

                    string[] parts = command.Split(' ');
                    string personName = parts[0];
                    string productName = parts[1];

                    Person person = null;
                    Product product = null;

                    for (int i = 0; i < people.Length; i++)
                        if (people[i].Name == personName) person = people[i];

                    for (int i = 0; i < products.Length; i++)
                        if (products[i].Name == productName) product = products[i];

                    if (person != null && product != null)
                        person.BuyProduct(product);
                }

                for (int i = 0; i < people.Length; i++)
                    people[i].PrintBag();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (FormatException)
            {
                Console.WriteLine("Помилка: введіть правильне число.");
            }
        }
    }
}
