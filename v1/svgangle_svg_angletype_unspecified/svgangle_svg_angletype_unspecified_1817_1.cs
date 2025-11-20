using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // contains SVGAngle and the SVG_ANGLETYPE_* constants

class Program
{
    static void Main()
    {
        // 1️⃣ Create a fresh SVGAngle instance
        SVGAngle angle = new SVGAngle();

        // 2️⃣ Assign a unit‑less value – this is interpreted as degrees
        angle.ValueAsString = "45";          // no unit suffix

        // 3️⃣ Inspect the UnitType – it will be SVG_ANGLETYPE_UNSPECIFIED (value 0)
        Console.WriteLine($"UnitType = {angle.UnitType} " +
                          $"(expected {SVGAngle.SVG_ANGLETYPE_UNSPECIFIED})");

        // 4️⃣ The numeric value is stored in degrees
        Console.WriteLine($"Angle value (degrees) = {angle.Value}");

        // --------------------------------------------------------------
        // 5️⃣ If you later provide an explicit unit, the UnitType changes
        angle.ValueAsString = "45deg";       // explicit degrees
        Console.WriteLine($"UnitType after explicit 'deg' = {angle.UnitType} " +
                          $"(expected {SVGAngle.SVG_ANGLETYPE_DEG})");
    }
}
