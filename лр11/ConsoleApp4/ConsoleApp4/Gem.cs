namespace ConsoleApp4
{
    public class Gem
    {
        public int Strength { get; }
        public int Agility { get; }
        public int Vitality { get; }

        public Gem(string gemType)
        {
            (Strength, Agility, Vitality) = gemType switch
            {
                "Ruby" => (7, 2, 5),
                "Emerald" => (1, 4, 9),
                "Amethyst" => (2, 8, 4),
                _ => (0, 0, 0)
            };
        }
    }
}
