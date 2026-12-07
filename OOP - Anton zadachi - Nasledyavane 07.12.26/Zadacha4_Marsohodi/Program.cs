using System;
using System.Collections.Generic;
using System.Text;

public abstract class Rover
{
    public string Name { get; set; }
    public int Energy { get; private set; }

    public Rover(string name, int energy)
    {
        Name = name;
        Energy = energy;
    }

    public abstract int GetEnergyCost(int distance);

    public void Travel(int distance)
    {
        int cost = GetEnergyCost(distance);

        if (Energy >= cost)
        {
            Energy -= cost;
            Console.WriteLine($"{Name} достигна модула. Оставаща енергия: {Energy}.");
        }
        else
        {
            int missing = cost - Energy;
            Console.WriteLine($"{Name} остава на място. Не достигат {missing} единици енергия.");
        }
    }
}

public class CargoRover : Rover
{
    public int CargoKg { get; set; }

    public CargoRover(string name, int energy, int cargoKg) : base(name, energy)
    {
        CargoKg = cargoKg;
    }

    public override int GetEnergyCost(int distance)
    {
        return 2 * distance + CargoKg;
    }
}

public class ScoutRover : Rover
{
    public bool CameraOn { get; set; }

    public ScoutRover(string name, int energy, bool cameraOn) : base(name, energy)
    {
        CameraOn = cameraOn;
    }

    public override int GetEnergyCost(int distance)
    {
        return distance + (CameraOn ? 5 : 0);
    }
}

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        List<Rover> rovers = new List<Rover>
        {
            new CargoRover("Атлас", 40, 12),
            new ScoutRover("Искра", 15, true),
            new CargoRover("Болт", 18, 3)
        };

        foreach (Rover rover in rovers)
        {
            rover.Travel(10);
        }

        Console.WriteLine("Натисни Enter за край...");
        Console.ReadLine();
    }
}
