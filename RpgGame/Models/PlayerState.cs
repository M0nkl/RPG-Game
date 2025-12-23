using System.Collections.Generic;
using RpgGame.Models;

namespace RpgGame.Models
{
    public class PlayerState
    {
        public string Name { get; set; } = string.Empty;
        public string Class { get; set; } = string.Empty;
        public int Level { get; set; }
        public int Experience { get; set; }
        public int MaxHp { get; set; }
        public int CurrentHp { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public List<ItemDto> Inventory { get; set; } = new List<ItemDto>();
    }
}
