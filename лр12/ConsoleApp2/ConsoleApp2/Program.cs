using System;
using System.Collections.Generic;
using System.Linq;

namespace Task2
{
    public abstract class Soldier
    {
        public string Name { get; }
        public bool IsAlive { get; set; } = true;
        protected Soldier(string name) => Name = name;
        public abstract void Respond();
    }

    public class RoyalGuard : Soldier
    {
        public RoyalGuard(string name) : base(name) { }
        public override void Respond()
        {
            if (IsAlive) Console.WriteLine($"Royal Guard {Name} is defending!");
        }
    }

    public class Footman : Soldier
    {
        public Footman(string name) : base(name) { }
        public override void Respond()
        {
            if (IsAlive) Console.WriteLine($"Footman {Name} is panicking!");
        }
    }

    public class King
    {
        public string Name { get; }
        public event Action Attacked;
        public King(string name) => Name = name;
        public void OnAttack()
        {
            Console.WriteLine($"King {Name} is under attack!");
            Attacked?.Invoke();
        }
    }

    class Program
    {
        static void Main()
        {
            string kingName = Console.ReadLine();
            var king = new King(kingName);

            var guardsLine = Console.ReadLine() ?? string.Empty;
            var footmenLine = Console.ReadLine() ?? string.Empty;

            var guards = guardsLine
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(n => new RoyalGuard(n))
                .ToList();

            var footmen = footmenLine
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(n => new Footman(n))
                .ToList();

            foreach (var g in guards) king.Attacked += g.Respond;
            foreach (var f in footmen) king.Attacked += f.Respond;

            string input;
            while ((input = Console.ReadLine()) != null && input != "End")
            {
                var parts = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0) continue;
                if (parts[0] == "Attack")
                {
                    king.OnAttack();
                }
                else if (parts[0] == "Kill" && parts.Length > 1)
                {
                    string name = parts[1];
                    var guard = guards.FirstOrDefault(g => g.Name == name && g.IsAlive);
                    if (guard != null)
                    {
                        guard.IsAlive = false;
                        king.Attacked -= guard.Respond;
                        continue;
                    }
                    var footman = footmen.FirstOrDefault(f => f.Name == name && f.IsAlive);
                    if (footman != null)
                    {
                        footman.IsAlive = false;
                        king.Attacked -= footman.Respond;
                    }
                }
            }
        }
    }
}
