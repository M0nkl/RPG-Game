using System;

namespace RpgGame.Models
{
    public class GameState
    {
        public DateTime SavedAt { get; set; }
        public PlayerState Player { get; set; } = new PlayerState();
        // Future: world state, quest progress etc.
    }
}
