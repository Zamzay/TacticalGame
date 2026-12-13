namespace TacticalGame.Core.Units;

public class Warrior : Unit
{
    public Warrior()
    {
        Name = "Воин";
        MaxHealth = 120;
        CurrentHealth = 120;
        Damage = 25;
        MoveRange = 2;
        AttackRange = 1;
    }

    public override int CalculateDamage(Unit target) => Damage;
}