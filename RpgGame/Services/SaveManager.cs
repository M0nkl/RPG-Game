using System;
using System.IO;
using System.Text.Json;
using System.Linq;
using System.Collections.Generic;
using RpgGame.Models;
using RpgGame.Inventory;
using RpgGame.Entities;

namespace RpgGame.Services
{
    public class SaveManager
    {
        private readonly string _savesDir;

        public SaveManager()
        {
            _savesDir = Path.Combine(AppContext.BaseDirectory, "Saves");
            if (!Directory.Exists(_savesDir))
                Directory.CreateDirectory(_savesDir);
        }

        private string SlotPath(int slot) => Path.Combine(_savesDir, $"save_slot_{slot}.json");

        public void Save(GameState state, int slot = 1)
        {
            state.SavedAt = DateTime.UtcNow;
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(state, options);
            File.WriteAllText(SlotPath(slot), json);
        }

        public GameState? Load(int slot = 1)
        {
            var path = SlotPath(slot);
            if (!File.Exists(path)) return null;
            try
            {
                var json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<GameState>(json);
            }
            catch
            {
                return null;
            }
        }

        public IEnumerable<int> AvailableSlots()
        {
            for (int i = 1; i <= 5; i++)
            {
                if (File.Exists(SlotPath(i))) yield return i;
            }
        }

        // Mapping helpers between runtime objects and DTOs
        public static ItemDto ToDto(Item item)
        {
            return new ItemDto
            {
                Id = item.Id,
                Name = item.Name,
                Type = item.Type.ToString(),
                HealAmount = item.HealAmount,
                AttackBonus = item.AttackBonus,
                DefenseBonus = item.DefenseBonus,
                HpBonus = item.HpBonus
            };
        }

        public static Item FromDto(ItemDto dto)
        {
            Enum.TryParse(dto.Type, out ItemType type);
            return new Item
            {
                Id = dto.Id,
                Name = dto.Name,
                Type = type,
                HealAmount = dto.HealAmount,
                AttackBonus = dto.AttackBonus,
                DefenseBonus = dto.DefenseBonus,
                HpBonus = dto.HpBonus
            };
        }

        public static PlayerState PlayerToState(Entities.Player player)
        {
            var state = new PlayerState
            {
                Name = player.Name,
                Class = player.Class,
                Level = player.Level,
                Experience = player.Experience,
                MaxHp = player.MaxHp,
                CurrentHp = player.CurrentHp,
                Attack = player.Attack,
                Defense = player.Defense,
                Inventory = player.Inventory.Items.Select(ToDto).ToList()
            };
            return state;
        }

        public static void ApplyPlayerState(Entities.Player player, PlayerState state)
        {
            player.Level = state.Level;
            player.Experience = state.Experience;
            player.MaxHp = state.MaxHp;
            player.CurrentHp = state.CurrentHp;
            player.Attack = state.Attack;
            player.Defense = state.Defense;
            player.Inventory.Clear();
            foreach (var dto in state.Inventory)
            {
                player.Inventory.AddItem(FromDto(dto));
            }
        }
    }
}
