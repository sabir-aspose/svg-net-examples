using System;
using Aspose.Svg.Drawing;   // contains Unit and Time

class Program
{
    static void Main()
    {
        // Create a Time object representing 3.5 seconds
        Time threeAndHalfSec = Unit.FromSeconds(3.5);

        // The Time object can now be passed to SVG APIs that expect a time value.
        // For demonstration we just print its type and the raw seconds value.
        Console.WriteLine($"Created a {threeAndHalfSec.GetType().Name} object.");
        // If the Time class exposes a property/value you could write it here,
        // e.g., Console.WriteLine($"Seconds = {threeAndHalfSec.Seconds}");
    }
}
