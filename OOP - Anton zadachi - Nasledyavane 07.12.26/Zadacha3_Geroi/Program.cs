using System;
using System.Text;

public class Character
{
    public string Name { get; set; }

    public Character(string name)
    {
        Name = name;
    }

    public virtual void Speak()
    {
        Console.WriteLine($"{Name}: Готов съм за приключение!");
    }
}

public class Dragon : Character
{
    public Dragon(string name) : base(name) { }

    public override void Speak()
    {
        Console.WriteLine($"{Name}: Пазете си шапките, ще бълвам огън!");
    }
}

public class Wizard : Character
{
    public Wizard(string name) : base(name) { }

    public override void Speak()
    {
        Console.WriteLine($"{Name}: Лунен лъч, покажи ни пътя!");
    }
}

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Character hero = new Character("Лео");
        Character dragon = new Dragon("Искро");
        Character wizard = new Wizard("Мира");

        hero.Speak();
        dragon.Speak();
        wizard.Speak();

        Console.WriteLine("Натисни Enter за край...");
        Console.ReadLine();
    }
}
