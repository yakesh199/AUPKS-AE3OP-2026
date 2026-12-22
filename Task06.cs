Console.Write("Enter your hero's name: ");
string? heroName = Console.ReadLine();
if (string.IsNullOrWhiteSpace(heroName)) heroName = "Unknown Hero";

Console.WriteLine("1. Warrior");
Console.WriteLine("2. Mage");
Console.Write("Selection (1 or 2): ");
string? choice = Console.ReadLine();

Character player;

if (choice == "2")
    player = new Mage(heroName);
else
{
    Console.Write("Elite Warrior? (y/n): ");
    if (Console.ReadLine() == "y")
        player = new EliteWarrior(heroName);
    else
        player = new Warrior(heroName);
}

if (player is Mage)
    Console.WriteLine("This character is a mage.");
else
    Console.WriteLine("This character is not a mage.");

if (player is Warrior warrior)
    Console.WriteLine($"{warrior.Name} has a shield block of {warrior.ShieldBlock}.");

Mage? mage = player as Mage;

if (mage != null)
    Console.WriteLine($"{mage.Name} is a mage with {mage.Mana} mana.");
else
    Console.WriteLine("The player is not a Mage.");

Queue<Character> dungeonEnemies = new Queue<Character>();
dungeonEnemies.Enqueue(new Goblin("Gorg the Sneaky"));
dungeonEnemies.Enqueue(new Goblin("Zib the Vile"));
dungeonEnemies.Enqueue(new Dragon("Ignis the Flame-Bringer"));

Console.WriteLine($"{player.Name} enters the dungeon!");

while (player.IsAlive && dungeonEnemies.Count > 0)
{
    Character currentEnemy = dungeonEnemies.Peek();
    Console.WriteLine($"\nA wild {currentEnemy.GetType().Name} appears: {currentEnemy.Name}!");

    while (player.IsAlive && currentEnemy.IsAlive)
    {
        Console.WriteLine("\nPress ENTER to attack!");
        Console.ReadLine();
        player.PerformAttack(currentEnemy);

        if (!currentEnemy.IsAlive)
        {
            Console.WriteLine($"You defeated {currentEnemy.Name}!");
            dungeonEnemies.Dequeue();
            break;
        }

        currentEnemy.PerformAttack(player);
    }
}

Console.WriteLine("\n--- END OF GAME ---");
if (player.IsAlive)
    Console.WriteLine("CONGRATULATIONS! You cleared the dungeon and won the game!");
else
    Console.WriteLine("YOU DID NOT SURVIVE! GAME OVER.");

public abstract class Character
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int AttackPower { get; set; }

    public bool IsAlive => Health > 0;

    protected string BattleCry { get; set; } = "Charge!";

    protected Character(string name, int health, int attackPower)
    {
        Name = name;
        MaxHealth = health;
        Health = health;
        AttackPower = attackPower;
    }

    public virtual void TakeDamage(int damage)
    {
        Health -= damage;

        if (Health < 0)
            Health = 0;

        Console.WriteLine($"{Name} takes {damage} damage! (HP: {Health}/{MaxHealth})");
    }

    public abstract void PerformAttack(Character target);
}

public class Warrior : Character
{
    public int ShieldBlock { get; set; } = 4;

    public Warrior(string name) : base(name, 120, 15)
    {
        BattleCry = "For the kingdom!";
    }

    public sealed override void PerformAttack(Character target)
    {
        Console.WriteLine($"{Name} shouts '{BattleCry}' and swings a heavy greatsword at {target.Name}!");
        target.TakeDamage(AttackPower);
    }

    public override void TakeDamage(int damage)
    {
        int finalDamage = Math.Max(1, damage - ShieldBlock);
        Console.WriteLine($"{Name} blocks {ShieldBlock} damage with their shield!");
        base.TakeDamage(finalDamage);
    }
}

public class EliteWarrior : Warrior
{
    public EliteWarrior(string name) : base($"Elite Member {name}")
    {
        AttackPower *= 2;
        ShieldBlock *= 2;
    }
}

public sealed class Mage : Character
{
    public int Mana { get; private set; } = 50;

    public Mage(string name) : base(name, 80, 25)
    {
        BattleCry = "By the power of the arcane!";
    }

    public override void PerformAttack(Character target)
    {
        if (Mana >= 20)
        {
            Mana -= 20;
            Console.WriteLine($"{Name} shouts '{BattleCry}' and casts a massive Fireball at {target.Name}! (Mana left: {Mana})");
            target.TakeDamage(AttackPower);
        }
        else
        {
            Console.WriteLine($"{Name} is out of mana! They whack {target.Name} weakly with a staff.");
            target.TakeDamage(5);
        }
    }
}

public class Dragon : Character
{
    public Dragon(string name) : base(name, 200, 20)
    {
        BattleCry = "You dare enter my lair?";
    }

    public override void PerformAttack(Character target)
    {
        Console.WriteLine($"{Name} roars '{BattleCry}' and breathes devastating fire across the battlefield!");
        target.TakeDamage(AttackPower);
    }
}

public class Goblin : Character
{
    public Goblin(string name) : base(name, 60, 10)
    {
        BattleCry = "Shiny things are mine!";
    }

    public override void PerformAttack(Character target)
    {
        Console.WriteLine($"{Name} cackles '{BattleCry}' and slashes with a rusty dagger!");
        target.TakeDamage(AttackPower);

        if (Random.Shared.Next(0, 100) < 30)
        {
            Console.WriteLine($"{Name} strikes a second time out of nowhere!");
            target.TakeDamage(AttackPower / 2);
        }
    }
}
