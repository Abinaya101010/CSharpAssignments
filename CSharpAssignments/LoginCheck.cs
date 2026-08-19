using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter login status (true/false): ");
        bool isLoginSuccessful = bool.Parse(Console.ReadLine());

        if (isLoginSuccessful)
        {
            Console.WriteLine("Login successful");
        }
        else
        {
            Console.WriteLine("Access denied");
        }
    }
}
