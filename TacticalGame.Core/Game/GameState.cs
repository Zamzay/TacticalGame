using TacticalGame.Core.Board;
using TacticalGame.Core.Serialization;
using TacticalGame.Core.Units;
using System.Collections.Generic;
using System.Linq;

namespace TacticalGame.Core.Game;

public class GameState
{
    public GameBoard Board { get; } = new();
    public List<Unit> PlayerUnits { get; } = new();
    public List<Unit> EnemyUnits { get; } = new();
    public List<string> BattleLog { get; } = new();

    public int CurrentRound { get; set; } = 1;
    public bool IsPlayerTurn { get; set; } = true;

    public bool IsPlayerVictory => !EnemyUnits.Any(u => u.IsAlive);
    public bool IsPlayerDefeat => !PlayerUnits.Any(u => u.IsAlive);
    public bool IsGameOver => IsPlayerVictory || IsPlayerDefeat;

    public void Log(string message)
    {
        BattleLog.Add($"[Раунд {CurrentRound}] {message}");
    }

    public void InitializeNewGame()
    {
        Board.Clear();
        PlayerUnits.Clear();
        EnemyUnits.Clear();
        BattleLog.Clear();
        CurrentRound = 1;
        IsPlayerTurn = true;

        // Отряд игрока
        var pWarrior = new Warrior();
        var pArcher = new Archer();
        var pMage = new Mage();

        Board.PlaceUnit(pWarrior, 2, 7);
        Board.PlaceUnit(pArcher, 4, 7);
        Board.PlaceUnit(pMage, 6, 7);
        PlayerUnits.AddRange(new List<Unit> { pWarrior, pArcher, pMage });

        // Отряд врага
        var eWarrior = new Warrior();
        var eArcher = new Archer();
        var eMage = new Mage();

        Board.PlaceUnit(eWarrior, 2, 0);
        Board.PlaceUnit(eArcher, 4, 0);
        Board.PlaceUnit(eMage, 6, 0);
        EnemyUnits.AddRange(new List<Unit> { eWarrior, eArcher, eMage });

        Log("Битва началась!");
    }

    public bool AllUnitsFinished(List<Unit> units)
    {
        return units.Where(u => u.IsAlive).All(u => u.HasMoved && u.HasAttacked);
    }

    // --- МЕТОДЫ ДЛЯ СОХРАНЕНИЯ ---

    public SaveGameState CreateSaveData()
    {
        return new SaveGameState
        {
            PlayerUnits = PlayerUnits.Where(u => u.IsAlive).ToList(),
            EnemyUnits = EnemyUnits.Where(u => u.IsAlive).ToList(),
            CurrentRound = CurrentRound,
            IsPlayerTurn = IsPlayerTurn
        };
    }

    public void LoadFromSaveData(SaveGameState data)
    {
        Board.Clear();
        PlayerUnits.Clear();
        EnemyUnits.Clear();

        CurrentRound = data.CurrentRound;
        IsPlayerTurn = data.IsPlayerTurn;

        foreach (var u in data.PlayerUnits)
        {
            PlayerUnits.Add(u);
            Board.PlaceUnit(u, u.X, u.Y);
        }
        foreach (var u in data.EnemyUnits)
        {
            EnemyUnits.Add(u);
            Board.PlaceUnit(u, u.X, u.Y);
        }
    }
} // <--- Вот эта скобка закрывает класс GameState. Все методы должны быть ДО неё!