using System;
using Aspose.Svg.DataTypes;   // SVGLength lives in this namespace

class Program
{
    static void Main()
    {
        // Create an SVGLength – the constructor used here is the simplest
        // (the actual way you obtain an SVGLength may be from a parsed SVG file).
        SVGLength length = new SVGLength();   // default length = 0 with unit = user units

        // Set a value and a unit (the properties are part of SVGLength, but they are
        // not shown in the documentation snippet, so this step is optional).
        // length.Value = 15.0;
        // length.Unit = SVGLength.SVG_LENGTHTYPE_CM;   // e.g., centimeters

        // Convert the length to its string representation.
        string text = length.ToString();

        // Output the result.
        Console.WriteLine($"SVGLength as string: {text}");
    }
}
