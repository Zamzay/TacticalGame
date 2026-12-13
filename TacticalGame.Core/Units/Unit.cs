namespace TacticalGame.Core.Units;

public abstract class Unit
{
    public int Id { get; set; }
    public string Name { get; protected set; } = string.Empty;
    public int MaxHealth { get; protected set; }
    public int CurrentHealth { get; set; }
    public int Damage { get; protected set; }
    public int MoveRange { get; protected set; }
    public int AttackRange { get; protected set; }
    public bool IsAreaAttack { get; protected set; } = false;
    public int X { get; set; }
    public int Y { get; set; }
    public bool HasMoved { get; set; }
    public bool HasAttacked { get; set; }

    public bool IsAlive => CurrentHealth > 0;

    // Метод, который будет реализован по-разному в наследниках
    public abstract int CalculateDamage(Unit target);

    public virtual void ResetTurn()
    {
        HasMoved = false;
        HasAttacked = false;
    }

    public void TakeDamage(int amount)
    {
        CurrentHealth = Math.Max(0, CurrentHealth - amount);
    }
}