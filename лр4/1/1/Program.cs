using System;

class Point
{
    public int X { get; set; }
    public int Y { get; set; }

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }
}

class Rectangle
{
    public Point TopLeft { get; set; }
    public Point BottomRight { get; set; }

    public Rectangle(Point topLeft, Point bottomRight)
    {
        TopLeft = topLeft;
        BottomRight = bottomRight;
    }

    public bool Contains(Point p)
    {
        return (p.X >= TopLeft.X && p.X <= BottomRight.X &&
                p.Y >= TopLeft.Y && p.Y <= BottomRight.Y);
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Введіть координати прямокутника (X1 Y1 X2 Y2):");
        string[] rectInput = Console.ReadLine().Split();
        int topLeftX = int.Parse(rectInput[0]);
        int topLeftY = int.Parse(rectInput[1]);
        int bottomRightX = int.Parse(rectInput[2]);
        int bottomRightY = int.Parse(rectInput[3]);

        Rectangle rect = new Rectangle(new Point(topLeftX, topLeftY), new Point(bottomRightX, bottomRightY));

        Console.WriteLine("Введіть кількість точок:");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Введіть координати точки {i + 1} (X Y):");
            string[] pointInput = Console.ReadLine().Split();
            int x = int.Parse(pointInput[0]);
            int y = int.Parse(pointInput[1]);

            Point p = new Point(x, y);
            Console.WriteLine($"Точка ({x}, {y}) всередині прямокутника? {rect.Contains(p)}");
        }
    }
}
