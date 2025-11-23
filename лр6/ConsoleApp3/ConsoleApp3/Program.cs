using System;

public class InvalidSongException : Exception
{
    public InvalidSongException(string message = "Невірна пісня.") : base(message) { }
}

public class InvalidArtistNameException : InvalidSongException
{
    public InvalidArtistNameException() : base("Ім'я виконавця повинно містити від 3 до 20 символів.") { }
}

public class InvalidSongNameException : InvalidSongException
{
    public InvalidSongNameException() : base("Назва пісні повинна містити від 3 до 30 символів.") { }
}

public class InvalidSongLengthException : InvalidSongException
{
    public InvalidSongLengthException() : base("Невірна тривалість пісні.") { }
    public InvalidSongLengthException(string message) : base(message) { }
}

public class InvalidSongMinutesException : InvalidSongLengthException
{
    public InvalidSongMinutesException() : base("Хвилини пісні повинні бути в межах 0–14.") { }
}

public class InvalidSongSecondsException : InvalidSongLengthException
{
    public InvalidSongSecondsException() : base("Секунди пісні повинні бути в межах 0–59.") { }
}

public class Song
{
    private string artist;
    private string name;
    private int minutes;
    private int seconds;

    public Song(string artist, string name, int minutes, int seconds)
    {
        Artist = artist;
        Name = name;
        Minutes = minutes;
        Seconds = seconds;
    }

    public string Artist
    {
        get { return artist; }
        private set
        {
            if (value.Length < 3 || value.Length > 20)
                throw new InvalidArtistNameException();
            artist = value;
        }
    }

    public string Name
    {
        get { return name; }
        private set
        {
            if (value.Length < 3 || value.Length > 30)
                throw new InvalidSongNameException();
            name = value;
        }
    }

    public int Minutes
    {
        get { return minutes; }
        private set
        {
            if (value < 0 || value > 14)
                throw new InvalidSongMinutesException();
            minutes = value;
        }
    }

    public int Seconds
    {
        get { return seconds; }
        private set
        {
            if (value < 0 || value > 59)
                throw new InvalidSongSecondsException();
            seconds = value;
        }
    }

    public int TotalSeconds => Minutes * 60 + Seconds;
}

class Program
{
    static void Main()
    {
        Console.Write("Введіть кількість пісень: ");
        int n = int.Parse(Console.ReadLine());
        Song[] playlist = new Song[n];
        int count = 0;
        int totalSeconds = 0;

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Введіть пісню #{i + 1} у форматі <ім'я виконавця>;<назва пісні>;<хвилини:секунди>: ");
            string input = Console.ReadLine();
            try
            {
                string[] parts = input.Split(';');
                if (parts.Length != 3)
                    throw new InvalidSongException();

                string artist = parts[0];
                string name = parts[1];
                string[] timeParts = parts[2].Split(':');
                if (timeParts.Length != 2)
                    throw new InvalidSongLengthException();

                int minutes = int.Parse(timeParts[0]);
                int seconds = int.Parse(timeParts[1]);

                Song song = new Song(artist, name, minutes, seconds);
                playlist[count++] = song;
                totalSeconds += song.TotalSeconds;
                Console.WriteLine("Пісня додана.");
            }
            catch (InvalidSongException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (FormatException)
            {
                Console.WriteLine("Невірний формат тривалості пісні.");
            }
        }

        int hours = totalSeconds / 3600;
        int minutesTotal = (totalSeconds % 3600) / 60;
        int secondsTotal = totalSeconds % 60;

        Console.WriteLine($"Пісень додано: {count}");
        Console.WriteLine($"Тривалість плейлиста: {hours}г {minutesTotal}хв {secondsTotal}с");
    }
}
