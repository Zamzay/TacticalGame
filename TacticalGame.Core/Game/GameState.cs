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

    public Difficulty Difficulty { get; set; } = Difficulty.Normal;
    public int CurrentRound { get; set; } = 1;
    public bool IsPlayerTurn { get; set; } = true;

    public bool IsPlayerVictory => !EnemyUnits.Any(u => u.IsAlive);
    public bool IsPlayerDefeat => !PlayerUnits.Any(u => u.IsAlive);
    public bool IsGameOver => IsPlayerVictory || IsPlayerDefeat;

    public void Log(string message)
    {
        BattleLog.Add($"[Раунд {CurrentRound}] {message}");
    }

    public void InitializeNewGame(Difficulty difficulty = Difficulty.Normal)
    {
        Difficulty = difficulty;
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

        // Отряд врага (базовые характеристики)
        var eWarrior = new Warrior();
        var eArcher = new Archer();
        var eMage = new Mage();

        // Настройка сложности для врагов
        switch (difficulty)
        {
            case Difficulty.Easy:
                eWarrior.MaxHealth = 90; eWarrior.CurrentHealth = 90; eWarrior.Damage = 18;
                eArcher.MaxHealth = 60; eArcher.CurrentHealth = 60; eArcher.Damage = 12;
                eMage.MaxHealth = 50; eMage.CurrentHealth = 50; eMage.Damage = 14;
                break;

            case Difficulty.Hard:
                eWarrior.MaxHealth = 150; eWarrior.CurrentHealth = 150; eWarrior.Damage = 30;
                eArcher.MaxHealth = 100; eArcher.CurrentHealth = 100; eArcher.Damage = 24;
                eMage.MaxHealth = 90; eMage.CurrentHealth = 90; eMage.Damage = 26;
                break;

            case Difficulty.Normal:
            default:
                // Оставляем стандартные характеристики
                break;
        }

        Board.PlaceUnit(eWarrior, 2, 0);
        Board.PlaceUnit(eArcher, 4, 0);
        Board.PlaceUnit(eMage, 6, 0);
        EnemyUnits.AddRange(new List<Unit> { eWarrior, eArcher, eMage });

        Log($"Битва началась! Сложность: {Difficulty}");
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
}