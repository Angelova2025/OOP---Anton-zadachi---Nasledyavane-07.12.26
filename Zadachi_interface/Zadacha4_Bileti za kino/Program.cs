using System;

interface ITicket
{
    int CalculatePrice(int count);
}

class StudentTicket : ITicket
{
    public int CalculatePrice(int count)
    {
        return count * 8;
    }
}

class RegularTicket : ITicket
{
    public int CalculatePrice(int count)
    {
        return count * 12;
    }
}

class Program
{
    static void Main()
    {
        ITicket student = new StudentTicket();
        ITicket regular = new RegularTicket();

        int studentPrice = student.CalculatePrice(3);
        int regularPrice = regular.CalculatePrice(2);

        Console.WriteLine($"Ученически билети: {studentPrice} лв.");
        Console.WriteLine($"Стандартни билети: {regularPrice} лв.");
        Console.WriteLine($"Общо за групата: {studentPrice + regularPrice} лв.");
    }
}
