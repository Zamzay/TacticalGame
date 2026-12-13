using TacticalGame.Core.Game;
using TacticalGame.Core.Units;

namespace TacticalGame.AI;

public class EnemyAI
{
    private readonly GameState _state;
    private readonly ActionResolver _resolver;

    public EnemyAI(GameState state, ActionResolver resolver)
    {
        _state = state;
        _resolver = resolver;
    }

    // Метод делает один шаг для конкретного врага
    public string TakeTurn(Unit enemy)
    {
        var target = FindNearestTarget(enemy);
        if (target == null) return "None";

        // 1. Если цель в радиусе атаки — бьём
        if (_state.Board.CanAttack(enemy, target))
        {
            _resolver.TryAttackUnit(enemy, target);
            return "Attack";
        }

        // 2. Если не в радиусе — идём в сторону цели
        if (!enemy.HasMoved)
        {
            MoveTowardsTarget(enemy, target);
        }

        // 3. После движения проверяем, можно ли атаковать (вдруг подошли)
        if (_state.Board.CanAttack(enemy, target) && !enemy.HasAttacked)
        {
            _resolver.TryAttackUnit(enemy, target);
            return "Attack"; // Если походили и ударили — анимация атаки
        }

        return "Walk"; // Если просто походили
    }

    private Unit? FindNearestTarget(Unit enemy)
    {
        return _state.PlayerUnits
            .Where(u => u.IsAlive)
            .OrderBy(u => Math.Abs(u.X - enemy.X) + Math.Abs(u.Y - enemy.Y)) // Манхэттенское расстояние
            .FirstOrDefault();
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