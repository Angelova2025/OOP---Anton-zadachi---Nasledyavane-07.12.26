using System;

interface IAnimal
{
    void MakeSound();
}

class Dog : IAnimal
{
    public void MakeSound()
    {
        Console.WriteLine("Бау!");
    }
}

class Cat : IAnimal
{
    public void MakeSound()
    {
        Console.WriteLine("Мяу!");
    }
}

class Program
{
    static void Main()
    {
        IAnimal animal = new Dog();
        animal.MakeSound();

        animal = new Cat();
        animal.MakeSound();
    }
}
