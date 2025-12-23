using System.Collections.Generic;
using RpgGame.Interfaces;
using RpgGame.Inventory;
using RpgGame.Effects;

namespace RpgGame.Entities
{
    public class Player : ICombatant
    {
        public string Name { get; }
        public string Class { get; }

        public int Level { get; set; }
        public int Experience { get; set; }

        public int MaxHp { get; set; }
        public int CurrentHp { get; set; }

        public int Attack { get; set; }
        public int Defense { get; set; }

        public int Gold { get; set; }

        public Inventory.Inventory Inventory { get; }

        public bool IsAlive => CurrentHp > 0;

        public List<IEffect> ActiveEffects { get; } = new();

        public Player(string name, string playerClass)
        {
            Name = name;
            Class = playerClass;

            Level = 1;
            Experience = 0;
            Gold = 50;

            Inventory = new Inventory.Inventory();

            switch (playerClass)
            {
                case "Warrior":
                case "Воин":
                    MaxHp = 120;
                    Attack = 10;
                    Defense = 8;
                    break;

                case "Mage":
                case "Маг":
                    MaxHp = 80;
                    Attack = 15;
                    Defense = 4;
                    break;

                case "Rogue":
                case "Разбойник":
                    MaxHp = 100;
                    Attack = 12;
                    Defense = 6;
                    break;

                default:
                    MaxHp = 100;
                    Attack = 10;
                    Defense = 5;
                    break;
            }

            // КРИТИЧЕСКИ ВАЖНО
            CurrentHp = MaxHp;
        }

        public void Heal(int amount)
        {
            CurrentHp = System.Math.Min(CurrentHp + amount, MaxHp);
        }

        public void TickEffects()
        {
            for (int i = ActiveEffects.Count - 1; i >= 0; i--)
            {
                var effect = ActiveEffects[i];
                effect.TurnsLeft--;

                if (effect.TurnsLeft <= 0)
                {
                    effect.Remove(this);
                    ActiveEffects.RemoveAt(i);
                }
            }
        }
    }
}
