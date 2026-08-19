using System;

class Program
{
    static bool IsValidName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        for (int i = 0; i < name.Length; i++)
        {
            char ch = name[i];
            if (!char.IsLetter(ch) && ch != ' ')
            {
                return false;
            }
        }

        return true;
    }

    static void Main()
    {
        Console.Write("Enter your name for ID card validation: ");
        string inputName = Console.ReadLine();

        if (IsValidName(inputName))
        {
            Console.WriteLine("Validation Result: Valid Name. Ready for ID printing.");
        }
        else
        {
            Console.WriteLine("Validation Result: Invalid Name. Digits or special characters are not allowed.");
        }
    }
}
