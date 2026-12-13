namespace TacticalGame.Core.Units;

public class Archer : Unit
{
    public Archer()
    {
        Name = "Лучник";
        MaxHealth = 80;
        CurrentHealth = 80;
        Damage = 18;
        MoveRange = 3;
        AttackRange = 3;
    }

    public override int CalculateDamage(Unit target) => Damage;
}