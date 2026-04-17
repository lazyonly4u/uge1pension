using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class PensionCalculator
{
    public const int PensionAge = 67;

    public Result Calculate(DateOnly birthDate)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Now);

        int age = today.Year - birthDate.Year;

        if (today.DayOfYear < birthDate.DayOfYear)
        {
            age--;
        }

        int yearsToPension = PensionAge - age;

        string message = null;

        if (yearsToPension < 5)
        {
            message = "You should check your pension savings.";
        }

        return new Result
        {
            Age = new Value(age),
            YearsToPension = new Value(yearsToPension),
            Message = message
        };
    }
}
