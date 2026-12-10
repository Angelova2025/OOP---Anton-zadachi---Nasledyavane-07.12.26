using System;

interface IReward
{
    int GetPoints();
}

class Coin : IReward
{
    public int GetPoints()
    {
        return 5;
    }
}

class Crystal : IReward
{
    public int GetPoints()
    {
        return 20;
    }
}

class Program
{
    static void Main()
    {
        IReward coin = new Coin();
        IReward crystal = new Crystal();

        int total = 2 * coin.GetPoints() + crystal.GetPoints();
        Console.WriteLine($"Общо точки: {total}");
    }
}
