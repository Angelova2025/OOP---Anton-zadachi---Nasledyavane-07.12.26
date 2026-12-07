using System;
using System.Text;

public class Robot
{
    public string Name { get; set; }

    public Robot(string name)
    {
        Name = name;
    }

    public void Introduce()
    {
        Console.WriteLine($"Аз съм робот {Name}.");
    }
}

public class LibrarianRobot : Robot
{
    public LibrarianRobot(string name) : base(name) { }

    public void FindBook(string title)
    {
        Console.WriteLine($"Намерих книгата „{title}“.");
    }
}

public class DeliveryRobot : Robot
{
    public DeliveryRobot(string name) : base(name) { }

    public void DeliverTo(int room)
    {
        Console.WriteLine($"Доставих книгата в стая {room}.");
    }
}

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        LibrarianRobot librarian = new LibrarianRobot("Букви");
        DeliveryRobot delivery = new DeliveryRobot("Роли");

        librarian.Introduce();
        librarian.FindBook("Малкият принц");
        delivery.Introduce();
        delivery.DeliverTo(204);

        Console.WriteLine("Натисни Enter за край...");
        Console.ReadLine();
    }
}
