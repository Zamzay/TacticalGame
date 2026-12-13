namespace TacticalGame.Core.Units;

public class Mage : Unit
{
    public Mage()
    {
        Name = "Маг";
        MaxHealth = 70;
        CurrentHealth = 70;
        Damage = 20;
        MoveRange = 2;
        AttackRange = 2;
        IsAreaAttack = true; // <--- Добавили это
    }

    public override int CalculateDamage(Unit target)
    {
        // Маг наносит больше урона, если у цели меньше половины здоровья
        return target.CurrentHealth < target.MaxHealth / 2 ? Damage + 10 : Damage;
    }
}