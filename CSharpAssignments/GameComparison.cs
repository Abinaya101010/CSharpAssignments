using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter Player A score: ");
        int playerA = int.Parse(Console.ReadLine());

        Console.Write("Enter Player B score: ");
        int playerB = int.Parse(Console.ReadLine());

        Console.WriteLine("\n--- Game Comparison Results ---");

        bool isAMore = playerA > playerB;
        Console.WriteLine($"Is Player A score more than B? {isAMore}");

        bool isEqual = playerA == playerB;
        Console.WriteLine($"Are scores equal? {isEqual}");

        bool isALessOrEqual = playerA <= playerB;
        Console.WriteLine($"Did Player A fail to beat Player B? {isALessOrEqual}");
    }
}
