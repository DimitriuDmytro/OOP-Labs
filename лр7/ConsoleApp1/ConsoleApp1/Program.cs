using System;

namespace Telephony
{
    interface ICallable
    {
        string Call(string number);
    }

    interface IBrowsable
    {
        string Browse(string url);
    }

    class StationaryPhone : ICallable
    {
        public string Call(string number)
        {
            foreach (char c in number)
            {
                if (!char.IsDigit(c))
                    return "Invalid number!";
            }
            return $"Calling... {number}";
        }
    }

    class Smartphone : ICallable, IBrowsable
    {
        public string Call(string number)
        {
            foreach (char c in number)
            {
                if (!char.IsDigit(c))
                    return "Invalid number!";
            }
            return $"Calling... {number}";
        }

        public string Browse(string url)
        {
            foreach (char c in url)
            {
                if (char.IsDigit(c))
                    return "Invalid URL!";
            }
            return $"Browsing: {url}!";
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Введіть номери телефонів через пробіл:");
            string[] phoneNumbers = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Console.WriteLine("Введіть URL-адреси через пробіл:");
            string[] websites = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            StationaryPhone stationaryPhone = new StationaryPhone();
            Smartphone smartphone = new Smartphone();

            foreach (string number in phoneNumbers) 
            {
                if (number.Length == 7)
                    Console.WriteLine(stationaryPhone.Call(number));
                else if (number.Length == 10)
                    Console.WriteLine(smartphone.Call(number));
                else
                    Console.WriteLine("Invalid number!");
            }

            foreach (string site in websites)
            {
                Console.WriteLine(smartphone.Browse(site));
            }
        }
    }
}
