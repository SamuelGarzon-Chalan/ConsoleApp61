using System;

class Weapon
{
    
    public const int MAX_WEAPON_LEVEL = 10;

  
    public readonly Guid WeaponId;
    public readonly DateTime CreatedDate;

    
    public string Name { get; set; }
    public int Damage { get; set; }


    public Weapon(string name, int damage)
    {
        Name = name;
        Damage = damage;

        WeaponId = Guid.NewGuid();
        CreatedDate = DateTime.Now;
    }

    public void DisplayWeapon()
    {
        Console.WriteLine("Weapon Created");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Damage: {Damage}");
        Console.WriteLine($"Weapon ID: {WeaponId}");
        Console.WriteLine($"Created: {CreatedDate.ToShortDateString()}");
        Console.WriteLine($"Max Weapon Level: {MAX_WEAPON_LEVEL}");
    }
}

class Program
{
    static void Main()
    {
        Weapon sword = new Weapon("Iron Sword", 12);
        sword.DisplayWeapon();
    }
}

