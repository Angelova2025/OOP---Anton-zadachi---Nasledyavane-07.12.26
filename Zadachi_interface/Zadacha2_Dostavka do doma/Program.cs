using System;

interface IDelivery
{
    void Deliver(string address);
}

class BicycleDelivery : IDelivery
{
    public void Deliver(string address)
    {
        Console.WriteLine($"Доставка с велосипед до {address}");
    }
}

class CarDelivery : IDelivery
{
    public void Deliver(string address)
    {
        Console.WriteLine($"Доставка с автомобил до {address}");
    }
}

class Program
{
    static void Main()
    {
        IDelivery bicycle = new BicycleDelivery();
        IDelivery car = new CarDelivery();

        bicycle.Deliver("ул. Роза 5");
        car.Deliver("ул. Липа 12");
    }
}
