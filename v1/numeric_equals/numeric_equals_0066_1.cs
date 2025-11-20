using System;
using Aspose.Svg.Drawing;          // Numeric, Unit, UnitType

class Program
{
    static void Main()
    {
        // Create two Unit objects that represent the same measurement.
        // (In real code you would obtain these from an SVG document or
        //  use a concrete numeric type such as Length, Angle, etc.)
        Unit first  = new Unit(10, UnitType.Cm);   // 10 cm
        Unit second = new Unit(10, UnitType.Cm);   // 10 cm

        // Numeric.Equals is inherited by Unit, so we can call it directly.
        bool areEqual = ((Numeric)first).Equals(second);

        Console.WriteLine($"Are the two units equal? {areEqual}");
        // Output: Are the two units equal? True
    }
}
