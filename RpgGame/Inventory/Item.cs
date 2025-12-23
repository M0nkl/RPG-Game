using RpgGame.Effects;
using System;
using System.Reflection;

namespace RpgGame.Inventory
{
    public class Item
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ItemType Type { get; set; }

        public int HealAmount { get; set; }

        public int AttackBonus { get; set; }
        public int DefenseBonus { get; set; }
        public int HpBonus { get; set; }

        public IEffect? Effect { get; set; }  
    }
}
