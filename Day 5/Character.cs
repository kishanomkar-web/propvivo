
using System;

class Character
{
    public string Name { get; private set; }
    public int Health { get; private set; } = 100;

    public Character()
    {
        Name = "Unknown";
    }

    public Character(string name)
    {
        Name = name;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
            return;

        Health -= damage;

        if (Health < 0)
            Health = 0;
    }

    public virtual void Attack()
    {
        Console.WriteLine($"{Name} attacks!");
    }

    public void Attack(int power)
    {
        Console.WriteLine($"{Name} deals {power} damage!");
    }
}
