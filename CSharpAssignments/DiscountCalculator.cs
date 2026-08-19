using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("--- Discount Calculator ---");
        
        Console.Write("Enter original price: ");
        double price = double.Parse(Console.ReadLine());

        Console.Write("Enter discount percentage : ");
        double discountPercent = double.Parse(Console.ReadLine());

        double finalPrice = price - (price * (discountPercent / 100.0));
        Console.WriteLine($"Final Price: ${finalPrice}");
    }
}
