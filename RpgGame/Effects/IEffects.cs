using RpgGame.Entities;

namespace RpgGame.Effects
{
    public interface IEffect
    {
        string Name { get; }
        int TurnsLeft { get; set; }

        void Apply(Player player);
        void Remove(Player player);
    }
}
