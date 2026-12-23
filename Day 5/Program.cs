
using System;
using System.Collections.Generic;

Character hero1 = new Character("Kishan");
Character hero2 = new Character("Omkar");

Console.WriteLine($"{hero1.Name} - HP: {hero1.Health}");
Console.WriteLine($"{hero2.Name} - HP: {hero2.Health}");

hero1.Attack();
hero1.Attack(50);

Console.WriteLine("\n--- Battle Squad ---");

List<Character> squad = new()
{
    new Warrior("Thor"),
    new Mage("Merlin"),
    new Dragon("Smaug")
};

foreach (Character c in squad)
{
    c.Attack();

    if (c is IFlyable flyer)
    {
        flyer.Fly();
    }

    c.TakeDamage(25);

    Console.WriteLine($"HP left: {c.Health}\n");
}
