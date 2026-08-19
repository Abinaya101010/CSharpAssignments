using System;

class Program
{
    static void Main()
    {
        int score = 50;
        Console.WriteLine($"Starting Quiz Score: {score}\n");

        Console.Write("Enter points to add for correct answer");
        int correctPoints = int.Parse(Console.ReadLine());
        score += correctPoints;
        Console.WriteLine($"Score after correct answer: {score}\n");

        Console.Write("Enter points to deduct for wrong answer:");
        int wrongPoints = int.Parse(Console.ReadLine());
        score -= wrongPoints;
        Console.WriteLine($"Score after wrong answer: {score}\n");

        Console.Write("Enter multiplier for bonus round:");
        int bonusMultiplier = int.Parse(Console.ReadLine());
        score *= bonusMultiplier;
        Console.WriteLine($"Score after bonus round: {score}\n");

        Console.Write("Enter penalty division factor:");
        int penaltyDivision = int.Parse(Console.ReadLine());
        score /= penaltyDivision;
        Console.WriteLine($"Final Score after penalty: {score}");
    }
}
