using System;
using RpgGame.Interfaces;

namespace RpgGame.Entities
{
    public class Enemy : ICombatant
    {
        public string Name { get; set; } = "Enemy";
        public int Level { get; set; }
        public int MaxHp { get; set; }
        public int CurrentHp { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }

        public bool IsAlive => CurrentHp > 0;

        public static Enemy GenerateFromTemplate(string templateName, int playerLevel)
        {
            var rnd = RandomProvider.Instance;
            var baseLevel = Math.Max(1, playerLevel + rnd.Next(-1, 2));

            switch (templateName)
            {
                case "Goblin":
                    return new Enemy
                    {
                        Name = "Goblin",
                        Level = baseLevel,
                        MaxHp = 30 + baseLevel * 5,
                        CurrentHp = 30 + baseLevel * 5,
                        Attack = 6 + baseLevel,
                        Defense = 2 + baseLevel / 2
                    };
                case "Skeleton":
                    return new Enemy
                    {
                        Name = "Skeleton",
                        Level = baseLevel,
                        MaxHp = 25 + baseLevel * 6,
                        CurrentHp = 25 + baseLevel * 6,
                        Attack = 7 + baseLevel,
                        Defense = 3 + baseLevel / 2
                    };
                case "Wolf":
                    return new Enemy
                    {
                        Name = "Wolf",
                        Level = baseLevel,
                        MaxHp = 35 + baseLevel * 6,
                        CurrentHp = 35 + baseLevel * 6,
                        Attack = 8 + baseLevel,
                        Defense = 3 + baseLevel / 2
                    };
                default:
                    return new Enemy
                    {
                        Name = "Bandit",
                        Level = baseLevel,
                        MaxHp = 28 + baseLevel * 5,
                        CurrentHp = 28 + baseLevel * 5,
                        Attack = 7 + baseLevel,
                        Defense = 3 + baseLevel / 2
                    };
            }
        }

        public static Enemy GenerateRandom(int playerLevel)
        {
            var templates = new[] { "Goblin", "Skeleton", "Wolf", "Bandit" };
            var rnd = RandomProvider.Instance;
            var chosen = templates[rnd.Next(templates.Length)];
            return GenerateFromTemplate(chosen, playerLevel);
        }
    }
}
