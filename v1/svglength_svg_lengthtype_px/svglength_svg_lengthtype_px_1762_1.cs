using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // 1️⃣  Create an array of numeric lengths (in pixels)
        double[] rectWidths = { 120.0, 250.0, 80.0 };

        // 2️⃣  Convert the numbers to a string that can be written to an SVG attribute.
        //     The helper appends the “px” suffix because we pass the pixel length type.
        string widthAttribute = SVGBuilderExtensions.FormatSvgLengths(
                                    rectWidths,
                                    LengthType.Px);   // LengthType.Px → uses SVG_LENGTHTYPE_PX internally

        Console.WriteLine($"width=\"{widthAttribute}\"");
        // Output: width="120px 250px 80px"

        // 3️⃣  Suppose we have read a length value from an SVG and want to know its unit.
        //     (Here we simulate it with a new SVGLength instance.)
        SVGLength length = new SVGLength(50.0, SVGLength.SVG_LENGTHTYPE_PX);

        // Verify the unit type
        if (length.UnitType == SVGLength.SVG_LENGTHTYPE_PX)
        {
            Console.WriteLine($"The length is {length.Value} pixels.");
        }
    }
}
