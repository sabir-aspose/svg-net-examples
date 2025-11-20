using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // 1. Define a length value in points.
        double[] pointValues = { 12.0, 24.0, 36.0 };

        // 2. Tell Aspose.SVG that the values are in the "pt" unit.
        //    The LengthType enum (part of Aspose.SVG) has a member for points.
        //    Here we use LengthType.PT – the enum is the parameter type of
        //    FormatSvgLengths, while the constant below is the numeric identifier.
        string lengthsInPt = SVGBuilderExtensions.FormatSvgLengths(
                                pointValues,
                                LengthType.PT);   // ← “pt” unit

        // 3. The formatted string can be used directly in an SVG attribute,
        //    e.g. as the value of the “stroke-width” attribute.
        Console.WriteLine("stroke-width=\"{0}\"", lengthsInPt);
        // Output: stroke-width="12pt 24pt 36pt"

        // 4. (Optional) Show how the constant matches the enum value.
        //    The constant is the underlying ushort that Aspose.SVG uses
        //    for the same unit type.
        Console.WriteLine("Constant value: {0}",
                          SVGLength.SVG_LENGTHTYPE_PT);
    }
}
