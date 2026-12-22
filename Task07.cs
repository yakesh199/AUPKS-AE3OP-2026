IAnimal[] animals =
{
    new Dog(),
    new Cat()
};

foreach (var animal in animals)
{
    animal.Speak();
}

ICombatant[] fighters =
{
    new Warrior { Name = "Aragorn", Health = 100, AttackPower = 25 },
    new Mage { Name = "Merlin", Health = 80, AttackPower = 40 }
};

foreach (var fighter in fighters)
{
    fighter.Attack();
    fighter.Defend();
}

Mage? mage = fighters[1] as Mage;
mage?.Heal(30);

Knight knight = new Knight();

IAttack attack = knight;
attack.Attack();

IDefend defend = knight;
defend.Attack();

public interface IAnimal
{
    void Speak();
}

public interface ICharacter
{
    string Name { get; set; }
    int Health { get; set; }

    void TakeDamage(int damage);
}

public interface ICombatant : ICharacter
{
    int AttackPower { get; set; }

    void Attack();
    void Defend();
}

public interface IHealer
{
    void Heal(int hp);
}

public interface IAttack
{
    void Attack();
}

public interface IDefend
{
    void Attack();
}

public class Dog : IAnimal
{
    public void Speak()
    {
        Console.WriteLine("Woof!");
    }
}

public class Cat : IAnimal
{
    public void Speak()
    {
        Console.WriteLine("Meow!");
    }
}

public class Warrior : ICombatant
{
    public string Name { get; set; } = "";
    public int Health { get; set; }
    public int AttackPower { get; set; }

    public void Attack()
    {
        Console.WriteLine($"{Name} attacks with a sword for {AttackPower} damage.");
    }

    public void Defend()
    {
        Console.WriteLine($"{Name} raises a shield to defend.");
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        Console.WriteLine($"{Name} takes {damage} damage. Current health: {Health}");
    }
}

public class Mage : ICombatant, IHealer
{
    public string Name { get; set; } = "";
    public int Health { get; set; }
    public int AttackPower { get; set; }

    public void Attack()
    {
        Console.WriteLine($"{Name} casts a fireball for {AttackPower} damage.");
    }

    public void Defend()
    {
        Console.WriteLine($"{Name} creates a magical barrier.");
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        Console.WriteLine($"{Name} takes {damage} damage.");
    }

    public void Heal(int hp)
    {
        Health += hp;
        Console.WriteLine($"{Name} recovered health.");
    }
}

public class Knight : IAttack, IDefend
{
    void IAttack.Attack()
    {
        Console.WriteLine("Knight attacks with a sword.");
    }

    void IDefend.Attack()
    {
        Console.WriteLine("Knight raises a shield to defend.");
    }
}
