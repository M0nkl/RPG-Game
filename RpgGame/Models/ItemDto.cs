using System;

namespace RpgGame.Models
{
    public class ItemDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int HealAmount { get; set; }
        public int AttackBonus { get; set; }
        public int DefenseBonus { get; set; }
        public int HpBonus { get; set; }
    }
}
