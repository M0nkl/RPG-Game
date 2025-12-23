namespace RpgGame.Interfaces
{
    public interface ICombatant
    {
        string Name { get; }
        int Level { get; set; }
        int MaxHp { get; set; }
        int CurrentHp { get; set; }
        int Attack { get; set; }
        int Defense { get; set; }

        bool IsAlive { get; }
    }
}
