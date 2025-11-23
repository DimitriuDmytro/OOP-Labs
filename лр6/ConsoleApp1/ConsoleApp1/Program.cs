using System;
using System.Text;

public class Book
{
    private string title;
    private string author;
    private decimal price;

    public Book(string author, string title, decimal price)
    {
        this.Author = author;
        this.Title = title;
        this.Price = price;
    }

    public string Author
    {
        get { return author; }
        protected set
        {
            string[] names = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (names.Length > 1 && char.IsDigit(names[1][0]))
            {
                throw new ArgumentException("Author error!");
            }
            author = value;
        }
    }

    public string Title
    {
        get { return title; }
        protected set
        {
            if (string.IsNullOrEmpty(value) || value.Length < 3)
            {
                throw new ArgumentException("Title error!");
            }
            title = value;
        }
    }

    public virtual decimal Price
    {
        get { return price; }
        protected set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Price error!");
            }
            price = value;
        }
    }

    public override string ToString()
    {
        var resultBuilder = new StringBuilder();
        resultBuilder.AppendLine($"Type: {this.GetType().Name}")
                     .AppendLine($"Title: {this.Title}")
                     .AppendLine($"Author: {this.Author}")
                     .AppendLine($"Price: {this.Price:f2}");
        return resultBuilder.ToString().TrimEnd();
    }
}

public class GoldenEditionBook : Book
{
    public GoldenEditionBook(string author, string title, decimal price)
        : base(author, title, price)
    {
    }

    public override decimal Price
    {
        get { return base.Price * 1.3m; }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Введіть автора книги: ");
            string author = Console.ReadLine();

            Console.Write("Введіть назву книги: ");
            string title = Console.ReadLine();

            Console.Write("Введіть ціну книги: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Book book = new Book(author, title, price);
            GoldenEditionBook goldenBook = new GoldenEditionBook(author, title, price);

            Console.WriteLine();
            Console.WriteLine("===== Звичайна книга =====");
            Console.WriteLine(book);

            Console.WriteLine();
            Console.WriteLine("===== Золоте видання =====");
            Console.WriteLine(goldenBook);
        }
        catch (ArgumentException ae)
        {
            Console.WriteLine(ae.Message);
        }
        catch (FormatException)
        {
            Console.WriteLine("Ціна повинна бути числом!");
        }
    }
}
