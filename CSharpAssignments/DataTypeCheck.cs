using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your age: ");
        int age = int.Parse(Console.ReadLine());

        Console.Write("Enter body temperature: ");
        float temperature = float.Parse(Console.ReadLine());

        Console.Write("Enter your grade: ");
        char grade = char.Parse(Console.ReadLine());

        Console.Write("Did you pass? (true/false): ");
        bool isPassed = bool.Parse(Console.ReadLine());

        Console.WriteLine();
        Console.WriteLine("Value: " + age + " | Type: " + age.GetType());
        Console.WriteLine("Value: " + temperature + " | Type: " + temperature.GetType());
        Console.WriteLine("Value: " + grade + " | Type: " + grade.GetType());
        Console.WriteLine("Value: " + isPassed + " | Type: " + isPassed.GetType());
    }
}
