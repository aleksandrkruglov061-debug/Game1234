using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Game game = new Game();
        game.Start();
    }
}

// ---------------- Игровая логика ----------------
class Game
{
    private Player player;
    private Random rnd = new Random();
    private List<string> enemyNames = new List<string> { "Гоблин", "Варвар", "Орк", "Троль" };
    private List<string> weaponNames = new List<string> { "Меч", "Кинжал", "Топор", "Эскалибур" };

    public void Start()
    {
        Console.Write("Добро пожаловать воин! Назови себя: ");
        string name = Console.ReadLine();
        player = new Player(name, 100);

        Console.WriteLine("\nНачинается игра! Наберите как можно больше очков.");
        while (player.IsAlive)
        {
            Enemy enemy = GenerateEnemy();
            Console.WriteLine($"\nПоявился враг: {enemy.Name} (HP: {enemy.CurrentHealth})");
            Battle(enemy);
        }

        Console.WriteLine($"\nИгра окончена! Ваш счёт: {player.Score}");
    }

    private Enemy GenerateEnemy()
    {
        string eName = enemyNames[rnd.Next(enemyNames.Count)];
        int hp = rnd.Next(30, 71);
        int dmg = rnd.Next(5, 16);
        Weapon w = new Weapon(weaponNames[rnd.Next(weaponNames.Count)], dmg);
        return new Enemy(eName, hp, w);
    }

    private void Battle(Enemy enemy)
    {
        // случайно даём игроку оружие и шанс на аптечку
        player.Weapon = new Weapon(weaponNames[rnd.Next(weaponNames.Count)], rnd.Next(8, 20));
        if (rnd.Next(0, 2) == 1) player.Aid = new Aid("Аптечка", rnd.Next(10, 31));
        else player.Aid = null;

        Console.WriteLine($"Ваше оружие: {player.Weapon.Name} (урон {player.Weapon.Damage})");
        if (player.Aid != null)
            Console.WriteLine($"У вас есть {player.Aid.Name} (+{player.Aid.HealAmount} HP)");

        while (player.IsAlive && enemy.IsAlive)
        {
            Console.Write("\nВыберите действие: 1 – Атака, 2 – Использовать аптечку: ");
            string action = Console.ReadLine();

            if (action == "2" && player.Aid != null)
            {
                player.UseAid();
                Console.WriteLine($"Вы восстановили здоровье до {player.CurrentHealth}");
            }
            else
            {
                int damage = player.Attack();
                enemy.TakeDamage(damage);
                Console.WriteLine($"Вы нанесли {damage} урона. У врага {enemy.CurrentHealth} HP");
            }

            if (enemy.IsAlive)
            {
                int eDamage = enemy.Attack();
                player.TakeDamage(eDamage);
                Console.WriteLine($"Враг наносит {eDamage} урона. У вас {player.CurrentHealth} HP");
            }
        }

        if (!enemy.IsAlive)
        {
            Console.WriteLine($"Поздравляю воин, ты победил! {enemy.Name}!");
            player.Score += 10;
        }
    }
}

// ---------------- Классы сущностей ----------------
class Player
{
    public string Name { get; }
    public int MaxHealth { get; }
    public int CurrentHealth { get; private set; }
    public int Score { get; set; }
    public Weapon Weapon { get; set; }
    public Aid Aid { get; set; }
    public bool IsAlive => CurrentHealth > 0;

    public Player(string name, int maxHealth)
    {
        Name = name;
        MaxHealth = maxHealth;
        CurrentHealth = maxHealth;
        Score = 0;
    }

    public int Attack()
    {
        return Weapon != null ? Weapon.Damage : 5;
    }

    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
        if (CurrentHealth < 0) CurrentHealth = 0;
    }

    public void UseAid()
    {
        if (Aid != null)
        {
            CurrentHealth += Aid.HealAmount;
            if (CurrentHealth > MaxHealth) CurrentHealth = MaxHealth;
            Aid = null;
        }
    }
}

class Enemy
{
    public string Name { get; }
    public int MaxHealth { get; }
    public int CurrentHealth { get; private set; }
    private Weapon weapon;
    public bool IsAlive => CurrentHealth > 0;

    public Enemy(string name, int maxHealth, Weapon weapon)
    {
        Name = name;
        MaxHealth = maxHealth;
        CurrentHealth = maxHealth;
        this.weapon = weapon;
    }

    public int Attack()
    {
        return weapon.Damage;
    }

    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
        if (CurrentHealth < 0) CurrentHealth = 0;
    }
}

class Aid
{
    public string Name { get; }
    public int HealAmount { get; }

    public Aid(string name, int healAmount)
    {
        Name = name;
        HealAmount = healAmount;
    }
}

class Weapon
{
    public string Name { get; }
    public int Damage { get; }

    public Weapon(string name, int damage)
    {
        Name = name;
        Damage = damage;
    }
}
