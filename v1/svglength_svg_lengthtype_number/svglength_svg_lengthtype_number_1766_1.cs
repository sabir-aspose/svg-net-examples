using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGLength lives here

class Program
{
    static void Main()
    {
        // A raw numeric value – user units (no unit suffix)
        double lengthValue = 120.0;

        // The constant that identifies the “unit‑less” type
        ushort lengthType = SVGLength.SVG_LENGTHTYPE_NUMBER;

        // Show the constant value (for debugging / logic decisions)
        Console.WriteLine($"Length value   : {lengthValue}");
        Console.WriteLine($"Length type ID : {lengthType}  (unit‑less)");

        // When you need the string that goes into an SVG attribute,
        // simply use the number itself – no unit suffix is added.
        string widthAttribute = lengthValue.ToString();   // e.g. "120"
        Console.WriteLine($"SVG width attribute string: {widthAttribute}");
    }
}
