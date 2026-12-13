using TacticalGame.Core.Units;

namespace TacticalGame.Core.Board;

public class GameBoard
{
    public const int Size = 8;
    public Unit?[,] Cells { get; } = new Unit?[Size, Size];

    public void Clear()
    {
        for (int x = 0; x < Size; x++)
            for (int y = 0; y < Size; y++)
                Cells[x, y] = null;
    }

    // Добавить юнита на поле
    public void PlaceUnit(Unit unit, int x, int y)
    {
        if (!IsInBounds(x, y))
            throw new ArgumentException("Координаты вне поля");

        Cells[x, y] = unit;
        unit.X = x;
        unit.Y = y;
    }

    // Убрать юнита с поля (если он умер)
    public void RemoveUnit(Unit unit)
    {
        if (IsInBounds(unit.X, unit.Y))
            Cells[unit.X, unit.Y] = null;
    }

    // Проверка границ
    public bool IsInBounds(int x, int y) => x >= 0 && x < Size && y >= 0 && y < Size;

    // Проверка, свободна ли клетка
    public bool IsCellFree(int x, int y) => IsInBounds(x, y) && Cells[x, y] == null;

    // Получить юнита в клетке
    public Unit? GetUnitAt(int x, int y) => IsInBounds(x, y) ? Cells[x, y] : null;

    // Проверка, входит ли цель в дальность атаки (использует манхэттенское расстояние)
    public bool CanAttack(Unit attacker, Unit target)
    {
        int distance = Math.Abs(attacker.X - target.X) + Math.Abs(attacker.Y - target.Y);
        return distance <= attacker.AttackRange;
    }
}