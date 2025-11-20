using System;
using Aspose.Svg.Drawing;          // Length, Unit are in this namespace

class Program
{
    static void Main()
    {
        // Create two Length objects in different units
        Length lengthInInches = Unit.FromInches(5.0);   // 5 in
        Length lengthInPoints = Unit.FromPoints(72.0); // 72 pt (1 in)

        // Subtract the second length from the first
        Length difference = lengthInInches - lengthInPoints;

        // Show the result (Length overrides ToString)
        Console.WriteLine($"Difference = {difference}");
    }
}
