using System;
using Aspose.Svg.Drawing;   // Angle lives in this namespace

class Program
{
    static void Main()
    {
        // -------------------------------------------------
        // Obtain two Angle instances – in a real scenario they
        // could come from parsing an SVG, from a transform, etc.
        // -------------------------------------------------
        Angle angleA = GetAngleFromSomewhere(30); // 30 °
        Angle angleB = GetAngleFromSomewhere(20); // 20 °

        // Use the overloaded > operator (Angle.op_GreaterThan)
        bool aIsGreaterThanB = angleA > angleB;

        Console.WriteLine($"Is angleA ({angleA}) > angleB ({angleB})? {aIsGreaterThanB}");
    }

    // Helper that pretends to create an Angle – replace with the
    // actual way you obtain an Angle in your code (e.g., new Angle(...),
    // Angle.FromDegrees(...), etc.).
    private static Angle GetAngleFromSomewhere(double degrees)
    {
        // The concrete constructor / factory method is not shown in the
        // documentation, so use whatever the library provides.
        // Here we just return a placeholder to illustrate the comparison.
        return (Angle)Activator.CreateInstance(typeof(Angle), degrees);
    }
}
