using System;
using Aspose.Svg.Drawing;   // contains Length, Unit, etc.

class Program
{
    static void Main()
    {
        // Create two Length values using the Unit helper class
        Length lengthInInches = Unit.FromInches(2.0);   // 2 inches
        Length lengthInPoints = Unit.FromPoints(72.0); // 72 points = 1 inch

        // Add the two Lengths – the + operator internally calls Length.op_Addition
        Length totalLength = lengthInInches + lengthInPoints;

        // Show the result (Length overrides ToString, so this prints the value and unit)
        Console.WriteLine($"Total length: {totalLength}");
    }
}
