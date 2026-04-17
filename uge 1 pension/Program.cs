using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter your birth date (yyyy-mm-dd): ");
        string input = Console.ReadLine();

        DateOnly birthDate = DateOnly.Parse(input);

        PensionCalculator calculator = new PensionCalculator();
        Result result = calculator.Calculate(birthDate);

        Console.WriteLine($"Age: {result.Age}");
        Console.WriteLine($"Years to pension: {result.YearsToPension}");

        if (!string.IsNullOrEmpty(result.Message))
        {
            Console.WriteLine(result.Message);
        }
    }
}