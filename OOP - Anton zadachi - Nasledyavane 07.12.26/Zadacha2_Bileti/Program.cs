using System;
using System.Globalization;
using System.Text;

public class Ticket
{
    public string ShowName { get; set; }
    public decimal Price { get; set; }

    public Ticket(string showName, decimal price)
    {
        ShowName = showName;
        Price = price;
    }

    public void PrintTicket()
    {
        Console.WriteLine($"Прожекция: {ShowName}");
        Console.WriteLine($"Цена: {Price.ToString("F2", CultureInfo.InvariantCulture)} евро");
    }
}

public class StudentTicket : Ticket
{
    public string SchoolName { get; set; }

    public StudentTicket(string showName, decimal price, string schoolName)
        : base(showName, price)
    {
        SchoolName = schoolName;
    }

    public void PrintStudentTicket()
    {
        PrintTicket();
        Console.WriteLine($"Училище: {SchoolName}");
    }
}

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        StudentTicket ticket = new StudentTicket(
            "Разходка сред звездите", 6.00m, "СУ „Йордан Йовков“");
        ticket.PrintStudentTicket();

        Console.WriteLine("Натисни Enter за край...");
        Console.ReadLine();
    }
}
