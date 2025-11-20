using System;
using Aspose.Svg.Drawing;   // contains Unit and Angle

class Program
{
    static void Main()
    {
        // Create an Angle of 30 degrees
        Angle thirtyDeg = Unit.FromDegrees(30.0);

        // Show the value – Angle inherits Unit, so ToString() works
        Console.WriteLine($"Angle = {thirtyDeg}");   // output: Angle = 30deg

        // The Angle can now be passed to any Aspose.SVG API that expects an Angle.
        // Example (hypothetical): someSvgElement.Rotate(thirtyDeg);
    }
}
