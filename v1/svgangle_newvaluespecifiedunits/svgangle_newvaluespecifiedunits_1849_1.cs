using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;          // contains SVGAngle and unit constants

class Program
{
    static void Main()
    {
        // Create a fresh SVGAngle instance (stand‑alone for demo purposes)
        SVGAngle angle = new SVGAngle();

        // Set the angle to 45 degrees using NewValueSpecifiedUnits
        // SVG_ANGLETYPE_DEG is the constant for degrees (ushort)
        angle.NewValueSpecifiedUnits(SVGAngle.SVG_ANGLETYPE_DEG, 45f);

        // Verify the stored value
        Console.WriteLine($"Angle value: {angle.ValueInSpecifiedUnits} deg");
        Console.WriteLine($"String representation: {angle.ValueAsString}");
    }
}
