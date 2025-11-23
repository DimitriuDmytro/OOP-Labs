using System;

namespace ConsoleApp4
{
    public class Weapon
    {
        private int minDamage;
        private int maxDamage;
        private Gem[] sockets;
        private string name;

        public Weapon(string type, string rarity, string name)
        {
            this.name = name;

            (minDamage, maxDamage, sockets) = type switch
            {
                "Axe" => (5, 10, new Gem[4]),
                "Sword" => (4, 6, new Gem[3]),
                "Knife" => (3, 4, new Gem[2]),
                _ => (0, 0, new Gem[0])
            };

            int multiplier = rarity switch
            {
                "Common" => 1,
                "Uncommon" => 2,
                "Rare" => 3,
                "Epic" => 5,
                _ => 1
            };

            minDamage *= multiplier;
            maxDamage *= multiplier;
        }

        public void AddGem(int index, string gemType)
        {
            if (index < 0 || index >= sockets.Length) return;
            sockets[index] = new Gem(gemType);
        }

        public void RemoveGem(int index)
        {
            if (index < 0 || index >= sockets.Length) return;
            sockets[index] = null;
        }

        public override string ToString()
        {
            int totalStr = 0, totalAgi = 0, totalVit = 0;

            foreach (var gem in sockets)
            {
                if (gem != null)
                {
                    totalStr += gem.Strength;
                    totalAgi += gem.Agility;
                    totalVit += gem.Vitality;
                }
            }

            int min = minDamage + totalStr * 2 + totalAgi;
            int max = maxDamage + totalStr * 3 + totalAgi * 4;

            return $"{name}: {min}-{max} Damage, +{totalStr} Strength, +{totalAgi} Agility, +{totalVit} Vitality";
        }
    }
}
