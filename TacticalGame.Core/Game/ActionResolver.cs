using TacticalGame.Core.Board;
using TacticalGame.Core.Units;

namespace TacticalGame.Core.Game;

public class ActionResolver
{
    private readonly GameState _state;

    // Событие для UI, чтобы запускать анимацию
    public event Action<Unit>? OnUnitAttacked;

    public ActionResolver(GameState state)
    {
        _state = state;
    }

    // ... (Метод GetAvailableMoves оставляем как был) ...
    public List<(int X, int Y)> GetAvailableMoves(Unit unit)
    {
        var availableMoves = new List<(int, int)>();
        var queue = new Queue<(int X, int Y, int Steps)>();
        queue.Enqueue((unit.X, unit.Y, 0));
        var visited = new HashSet<(int X, int Y)> { (unit.X, unit.Y) };

        while (queue.Count > 0)
        {
            var (x, y, steps) = queue.Dequeue();
            if (steps == unit.MoveRange) continue;
            var directions = new[] { (0, 1), (0, -1), (1, 0), (-1, 0) };

            foreach (var (dx, dy) in directions)
            {
                int nx = x + dx;
                int ny = y + dy;
                if (_state.Board.IsInBounds(nx, ny) && _state.Board.IsCellFree(nx, ny) && !visited.Contains((nx, ny)))
                {
                    visited.Add((nx, ny));
                    availableMoves.Add((nx, ny));
                    queue.Enqueue((nx, ny, steps + 1));
                }
            }
        }
        return availableMoves;
    }

    // ... (Метод TryMoveUnit оставляем как был) ...
    public bool TryMoveUnit(Unit unit, int targetX, int targetY)
    {
        if (unit.HasMoved) return false;
        var availableMoves = GetAvailableMoves(unit);
        if (availableMoves.Contains((targetX, targetY)))
        {
            _state.Board.RemoveUnit(unit);
            _state.Board.PlaceUnit(unit, targetX, targetY);
            unit.HasMoved = true;
            _state.Log($"{unit.Name} переместился на ({targetX}, {targetY}).");
            return true;
        }
        return false;
    }

    // НОВЫЙ ИСПРАВЛЕННЫЙ Метод атаки с событием и AoE
    public bool TryAttackUnit(Unit attacker, Unit target)
    {
        if (attacker.HasAttacked) return false;
        if (!attacker.IsAlive || !target.IsAlive) return false;
        if (!_state.Board.CanAttack(attacker, target)) return false;

        attacker.HasAttacked = true;
        int baseDamage = attacker.CalculateDamage(target);

        if (attacker.IsAreaAttack)
        {
            _state.Log($"{attacker.Name} применяет заклинание по площади!");
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    int checkX = target.X + dx;
                    int checkY = target.Y + dy;
                    var unitInArea = _state.Board.GetUnitAt(checkX, checkY);

                    if (unitInArea != null && unitInArea.IsAlive)
                    {
                        bool isEnemy = _state.EnemyUnits.Contains(attacker)
                            ? _state.PlayerUnits.Contains(unitInArea)
                            : _state.EnemyUnits.Contains(unitInArea);

                        if (isEnemy)
                        {
                            int dmg = attacker.CalculateDamage(unitInArea);
                            unitInArea.TakeDamage(dmg);
                            _state.Log($"{unitInArea.Name} получает {dmg} урона от магии (HP: {unitInArea.CurrentHealth}).");

                            if (!unitInArea.IsAlive)
                            {
                                _state.Board.RemoveUnit(unitInArea);
                                _state.Log($"{unitInArea.Name} погиб от магии!");
                            }
                        }
                    }
                }
            }
        }
        else
        {
            target.TakeDamage(baseDamage);
            _state.Log($"{attacker.Name} атаковал {target.Name} и нанёс {baseDamage} урона. (HP: {target.CurrentHealth})");

            if (!target.IsAlive)
            {
                _state.Board.RemoveUnit(target);
                _state.Log($"{target.Name} погиб!");
            }
        }

        // Вызываем событие для анимации
        OnUnitAttacked?.Invoke(attacker);
        return true;
    }
}