using RpgGame.Entities;

namespace RpgGame.Effects
{
    public class DefenseBoostEffect : IEffect
    {
        public string Name => "Усиление защиты";
        public int TurnsLeft { get; set; } = 3;

        private int bonus = 5;

        public void Apply(Player player)
        {
            player.Defense += bonus;
        }

        public void Remove(Player player)
        {
            player.Defense -= bonus;
        }
    }
}
