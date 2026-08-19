using System;

class Program
{
    static void Main()
    {
        Console.Write("Is username valid? (true/false): ");
        bool isUsernameValid = bool.Parse(Console.ReadLine());

        Console.Write("Is password valid? (true/false): ");
        bool isPasswordValid = bool.Parse(Console.ReadLine());

        Console.WriteLine("\n--- Logical Operator Checks ---");

        bool loginSuccessful = isUsernameValid && isPasswordValid;
        Console.WriteLine("Both valid (&&): " + loginSuccessful);

        bool atLeastOneValid = isUsernameValid || isPasswordValid;
        Console.WriteLine("At least one valid (||): " + atLeastOneValid);

        Console.WriteLine("Opposite of username status (!): " + (!isUsernameValid));

        Console.WriteLine("\n--- Authentication Result ---");
        if (loginSuccessful)
        {
            Console.WriteLine("Access Granted");
        }
        else
        {
            Console.WriteLine("Access Denied");
        }
    }
}
