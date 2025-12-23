using RpgGame.Entities;

namespace RpgGame.Effects
{
    public class AttackBoostEffect : IEffect
    {
        public string Name => "Усиление атаки";
        public int TurnsLeft { get; set; } = 3;

        private int bonus = 5;

        public void Apply(Player player)
        {
            player.Attack += bonus;
        }

        public void Remove(Player player)
        {
            player.Attack -= bonus;
        }
    }
}
