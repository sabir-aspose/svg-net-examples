using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // 1. A numeric length expressed in “ex” units
        double[] exValues = { 2.0, 4.5, 1.0 };

        // 2. Use the constant to indicate the unit type
        ushort unit = SVGLength.SVG_LENGTHTYPE_EXS;   // = ex

        // 3. For demonstration we simply write the constant and the values
        Console.WriteLine($"Unit type constant: {unit} (ex)");

        // 4. Format the values as an SVG length string.
        //    The FormatSvgLengths method expects a LengthType enum, but we can
        //    still show how the constant would be used when constructing an SVGLength.
        string formatted = SVGBuilderExtensions.FormatSvgLengths(
                              exValues,
                              LengthType.Number);   // we keep the numeric part only

        Console.WriteLine($"Formatted (numeric only): {formatted}");

        // 5. If you later need an actual SVGLength, you would assign the unit:
        //    (illustrative – the constructor/property is not shown in the docs)
        // SVGLength length = new SVGLength(2.0, SVGLength.SVG_LENGTHTYPE_EXS);
        // Console.WriteLine(length.ToString());   // would output "2ex"
    }
}
