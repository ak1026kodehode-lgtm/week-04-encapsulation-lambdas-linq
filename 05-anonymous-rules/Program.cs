using System.IO.Compression;
using Microsoft.VisualBasic;

List<int> readings = new List<int> { 12, 88, 41, 93, 55, 7, 24, 36 };

// TODO: Kall PrintMatching minst tre ganger med ulike lambdas.

static void PrintMatching(List<int> values, Func<int, bool> condition)
{
    foreach (int value in values)
    {
        if (condition(value))
        {
            Console.WriteLine(value);
        }
    }
}

var Between40And80 = readings.Where(x => x > 20 && x < 60);

Console.WriteLine("Greater than 60:");
PrintMatching(readings, x => x >= 60);
Console.WriteLine("Odd Numbers:");
PrintMatching(readings, x => x % 2 == 1);
Console.WriteLine("Between 40 and 80:");
PrintMatching(readings, x => x > 20 && x < 60);