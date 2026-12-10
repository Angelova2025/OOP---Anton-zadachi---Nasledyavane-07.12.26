using System;

interface IRobot
{
    void Work();
}

class CleaningRobot : IRobot
{
    private string name;

    public CleaningRobot(string name)
    {
        this.name = name;
    }

    public void Work()
    {
        Console.WriteLine($"{name} мие пода.");
    }
}

class LibraryRobot : IRobot
{
    private string name;

    public LibraryRobot(string name)
    {
        this.name = name;
    }

    public void Work()
    {
        Console.WriteLine($"{name} подрежда книги.");
    }
}

class Program
{
    static void Main()
    {
        IRobot[] robots =
        {
            new CleaningRobot("Роби"),
            new LibraryRobot("Бук"),
            new CleaningRobot("Искра")
        };

        foreach (IRobot robot in robots)
        {
            robot.Work();
        }
    }
}
