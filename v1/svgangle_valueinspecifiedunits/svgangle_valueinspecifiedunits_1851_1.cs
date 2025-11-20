using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // contains SVGAngle

class Program
{
    static void Main()
    {
        // 1. Create a fresh SVGAngle instance
        SVGAngle angle = new SVGAngle();

        // 2. Initialise it to 90 degrees
        //    NewValueSpecifiedUnits sets both the numeric value and the unit type.
        angle.NewValueSpecifiedUnits(SVGAngle.SVG_ANGLETYPE_DEG, 90f);

        // 3. Read the value in the current units (degrees)
        Console.WriteLine($"Angle = {angle.ValueInSpecifiedUnits} deg");   // 90

        // 4. Change the stored unit to radians – the underlying geometric angle stays the same.
        angle.ConvertToSpecifiedUnits(SVGAngle.SVG_ANGLETYPE_RAD);

        // 5. The same angle is now expressed in radians
        Console.WriteLine($"Angle = {angle.ValueInSpecifiedUnits} rad");   // ≈1.570796
        Console.WriteLine($"String form = {angle.ValueAsString}");        // "1.570796rad"
    }
}
