using System;
using System.Collections.Generic;

namespace ConsoleApp4
{
    public class Program
    {
        public static void Main()
        {
            Dictionary<string, Weapon> weapons = new Dictionary<string, Weapon>();
            string input;

            while ((input = Console.ReadLine()) != "END")
            {
                string[] parts = input.Split(';');
                string command = parts[0];

                switch (command)
                {
                    case "Create":
                        string[] weaponInfo = parts[1].Split();
                        string rarity = weaponInfo[0];
                        string type = weaponInfo[1];
                        string name = parts[2];
                        weapons[name] = new Weapon(type, rarity, name);
                        break;

                    case "Add":
                        weapons[parts[1]].AddGem(int.Parse(parts[2]), parts[3]);
                        break;

                    case "Remove":
                        weapons[parts[1]].RemoveGem(int.Parse(parts[2]));
                        break;

                    case "Print":
                        Console.WriteLine(weapons[parts[1]]);
                        break;
                }
            }
        }
    }
}
