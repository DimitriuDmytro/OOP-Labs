using System;

enum Season
{
    Autumn = 1,
    Spring = 2,
    Winter = 3,
    Summer = 4
}

enum DiscountType
{
    None,
    VIP,
    SecondVisit
}

class PriceCalculator
{
    private decimal pricePerDay;
    private int numberOfDays;
    private Season season;
    private DiscountType discountType;

    public PriceCalculator(decimal pricePerDay, int numberOfDays, Season season, DiscountType discountType)
    {
        this.pricePerDay = pricePerDay;
        this.numberOfDays = numberOfDays;
        this.season = season;
        this.discountType = discountType;
    }

    public decimal CalculatePrice()
    {
        decimal totalPrice = pricePerDay * numberOfDays;
        totalPrice *= (int)season;

        switch (discountType)
        {
            case DiscountType.VIP:
                totalPrice *= 0.80m;
                break;
            case DiscountType.SecondVisit:
                totalPrice *= 0.90m;
                break;
            case DiscountType.None:
            default:
                break;
        }

        return totalPrice;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть ціну за день:");
        decimal pricePerDay = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Введіть кількість днів:");
        int numberOfDays = int.Parse(Console.ReadLine());

        Console.WriteLine("Введіть сезон (Autumn, Spring, Winter, Summer):");
        Season season = (Season)Enum.Parse(typeof(Season), Console.ReadLine(), true);

        Console.WriteLine("Введіть тип знижки (None, VIP, SecondVisit):");
        DiscountType discountType = (DiscountType)Enum.Parse(typeof(DiscountType), Console.ReadLine(), true);

        PriceCalculator calculator = new PriceCalculator(pricePerDay, numberOfDays, season, discountType);
        decimal finalPrice = calculator.CalculatePrice();

        Console.WriteLine($"Фінальна ціна: {finalPrice:F2}");
    }
}
