using System;
using System.Collections.Generic;

namespace ConsoleApp3
{
    public class Program
    {
        public static void Main()
        {
            string[] input = Console.ReadLine().Split();
            int n = int.Parse(Console.ReadLine());

            List<TrafficLight> lights = new List<TrafficLight>();
            foreach (string color in input)
            {
                lights.Add(new TrafficLight(Enum.Parse<LightColor>(color, true)));
            }

            for (int i = 0; i < n; i++)
            {
                foreach (var light in lights)
                {
                    light.Change();
                    Console.Write(light.Color + " ");
                }
                Console.WriteLine();
            }
        }
    }

    public enum LightColor { Red, Green, Yellow }

    public class TrafficLight
    {
        public LightColor Color { get; private set; }

        public TrafficLight(LightColor color)
        {
            Color = color;
        }

        public void Change()
        {
            Color = Color switch
            {
                LightColor.Red => LightColor.Green,
                LightColor.Green => LightColor.Yellow,
                LightColor.Yellow => LightColor.Red,
                _ => Color
            };
        }
    }
}
