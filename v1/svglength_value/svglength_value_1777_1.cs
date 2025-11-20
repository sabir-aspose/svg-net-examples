using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGLength lives here

class Program
{
    static void Main()
    {
        // Create a length that represents “0.5cm”
        SVGLength length = new SVGLength();
        length.ValueAsString = "0.5cm";   // parses and fills all fields

        // 1. Read the value in user units (default is pixels)
        Console.WriteLine($"User‑unit value: {length.Value}");   // e.g. 18.9 (px)

        // 2. Change the length using the Value property (still in user units)
        length.Value = 30f;               // now 30 user‑units (px)

        // 3. Observe the automatic updates
        Console.WriteLine($"Updated string: {length.ValueAsString}"); // “30px”
        Console.WriteLine($"Value in original units: {length.ValueInSpecifiedUnits}"); // 30

        // 4. Convert to a different unit without changing the underlying size
        length.ConvertToSpecifiedUnits(UnitType.SVG_LENGTHTYPE_MM);
        Console.WriteLine($"Converted string: {length.ValueAsString}"); // “7.9375mm”
    }
}
