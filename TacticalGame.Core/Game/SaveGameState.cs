using TacticalGame.Core.Units;
using System.Collections.Generic;

namespace TacticalGame.Core.Serialization
{
    public class SaveGameState
    {
        public List<Unit> PlayerUnits { get; set; } = new();
        public List<Unit> EnemyUnits { get; set; } = new();
        public int CurrentRound { get; set; }
        public bool IsPlayerTurn { get; set; }
    }
}