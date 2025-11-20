using System;
using Aspose.Svg.Drawing;          // Numeric lives in this namespace

class Program
{
    static void Main()
    {
        // Create a concrete Numeric object – Unit represents a length with a unit.
        // Here we create a length of 12.5 centimeters.
        Unit length = Unit.FromCentimeters(12.5);

        // Get the string representation using Numeric.ToString()
        string lengthText = length.ToString();

        // Show the result
        Console.WriteLine($"Length = {lengthText}");
    }
}
