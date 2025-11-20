using System;
using Aspose.Svg.DataTypes;   // SVGAngle lives here

class Program
{
    static void Main()
    {
        // 1️⃣ Create an angle of 45 degrees.
        SVGAngle angle = new SVGAngle();
        angle.NewValueSpecifiedUnits(SVGAngle.SVG_ANGLETYPE_DEG, 45f);
        Console.WriteLine($"Original angle : {angle}");   // → "45deg"

        // 2️⃣ Switch the stored unit to radians – the numeric value stays 45.
        angle.ConvertToSpecifiedUnits(SVGAngle.SVG_ANGLETYPE_RAD);
        Console.WriteLine($"After conversion: {angle}"); // → "45rad"

        // 3️⃣ The underlying numeric value is unchanged.
        // (If you need it, you can read angle.ValueInSpecifiedUnits – same as before.)
    }
}
