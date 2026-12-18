using TacticalGame.Core.Game;
using TacticalGame.Core.Units;

namespace TacticalGame.AI;

public class EnemyAI
{
    private readonly GameState _state;
    private readonly ActionResolver _resolver;

    private readonly Difficulty _difficulty;

    public EnemyAI(GameState state, ActionResolver resolver)
    {
        _state = state;
        _resolver = resolver;
        _difficulty = state.Difficulty;
    }

    // Метод делает один шаг для конкретного врага
    public string TakeTurn(Unit enemy)
    {
        var target = FindNearestTarget(enemy);
        if (target == null) return "None";

        // На лёгком уровне иногда "тупит" — пропускает ход
        if (_difficulty == Difficulty.Easy && Random.Shared.Next(100) < 20)
        {
            return "None";
        }

        if (_state.Board.CanAttack(enemy, target))
        {
            _resolver.TryAttackUnit(enemy, target);
            return "Attack";
        }

        if (!enemy.HasMoved)
            MoveTowardsTarget(enemy, target);

        if (_state.Board.CanAttack(enemy, target) && !enemy.HasAttacked)
        {
            _resolver.TryAttackUnit(enemy, target);
            return "Attack";
        }

        return "Walk";
    }

    private Unit? FindNearestTarget(Unit enemy)
    {
        if (_difficulty == Difficulty.Hard)
        {
            // На сложном — бьём самого слабого (меньше всего HP)
            return _state.PlayerUnits
                .Where(u => u.IsAlive)
                .OrderBy(u => u.CurrentHealth)
                .FirstOrDefault();
        }
        else
        {
            // По умолчанию — ближайший
            return _state.PlayerUnits
                .Where(u => u.IsAlive)
                .OrderBy(u => Math.Abs(u.X - enemy.X) + Math.Abs(u.Y - enemy.Y))
                .FirstOrDefault();
        }
    }

    private void MoveTowardsTarget(Unit enemy, Unit target)
    {
        var availableMoves = _resolver.GetAvailableMoves(enemy);
        if (!availableMoves.Any()) return;

        // Ищем клетку, которая максимально приблизит нас к цели
        var bestMove = availableMoves
            .OrderBy(m => Math.Abs(m.X - target.X) + Math.Abs(m.Y - target.Y))
            .First();

        _resolver.TryMoveUnit(enemy, bestMove.X, bestMove.Y);
    }
}