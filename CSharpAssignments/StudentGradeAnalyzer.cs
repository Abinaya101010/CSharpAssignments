using System;

class Program
{
    static double CalculateAverage(int[] marks)
    {
        int sum = 0;
        for (int i = 0; i < marks.Length; i++)
        {
            sum += marks[i];
        }
        return (double)sum / marks.Length;
    }

    static void Main()
    {
        int[] marks = new int[5];

        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Enter marks for Subject {i + 1}: ");
            marks[i] = int.Parse(Console.ReadLine());
        }

        double average = CalculateAverage(marks);
        Console.WriteLine($"\nAverage Marks: {average:F2}");

        if (average >= 40)
        {
            Console.WriteLine("Status: Passed");
        }
        else
        {
            Console.WriteLine("Status: Failed");
        }
    }
}
