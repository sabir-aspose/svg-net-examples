using System;
using Aspose.Svg.Drawing;   // contains Unit and Length

class Program
{
    static void Main()
    {
        // Create a Length of 2.5 inches
        Length lengthInInches = Unit.FromInches(2.5);

        // Show the value and its unit
        Console.WriteLine($"Length: {lengthInInches}");   // e.g. "2.5in"
    }
}
