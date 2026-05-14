using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("===== Coffee Billing System =====");

        Console.Write("Enter number of coffees: ");
        int coffee = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter price of one coffee: ");
        double price = Convert.ToDouble(Console.ReadLine());

        double total = coffee * price;

        Console.WriteLine("Total Bill = $" + total);

        Console.WriteLine("Thank You!");
    }
}