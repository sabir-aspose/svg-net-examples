using System;
using Aspose.Svg;                 // core SVG classes
using Aspose.Svg.DataTypes;      // SVGLength, SVGLengthUnitType, etc.

class Program
{
    static void Main()
    {
        // 1. Create a new SVGLength (initially 0 user units)
        SVGLength length = new SVGSVGElement().CreateSVGLength();

        // 2. Set the length using a numeric value (user units)
        length.Value = 25.0;                     // 25 user units

        // 3. Or set it using a string with an explicit unit
        length.ValueAsString = "5cm";            // overrides Value

        // 4. Read the unit type (constant defined on SVGLength)
        Console.WriteLine($"Unit type: {length.UnitType}");   // e.g., SVG_LENGTHTYPE_CM

        // 5. Get the numeric value in user units
        Console.WriteLine($"Value (user units): {length.Value}");

        // 6. Print the whole object
        Console.WriteLine($"Length as string: {length.ToString()}");
    }
}
