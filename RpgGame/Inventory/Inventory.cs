using System;
using System.Collections.Generic;
using System.Linq;

namespace RpgGame.Inventory
{
    public class Inventory
    {
        private readonly List<Item> _items = new List<Item>();

        public IReadOnlyList<Item> Items => _items.AsReadOnly();

        public void AddItem(Item item)
        {
            if (item == null) return;
            _items.Add(item);
        }

        public bool RemoveItem(Guid id)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            if (item == null) return false;
            _items.Remove(item);
            return true;
        }

        public Item? GetItem(Guid id) => _items.FirstOrDefault(i => i.Id == id);

        public Item? GetConsumable()
        {
            return _items.FirstOrDefault(i => i.Type == ItemType.Consumable);
        }

        public void Clear() => _items.Clear();
    }
}
