using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains a <rect> with a width expressed in centimeters.
        var doc = new SVGDocument("sample.svg");   // sample.svg → <rect width="5cm" height="2cm" />

        // Get the first <rect> element.
        var rect = (SVGRectElement)doc.GetElementsByTagName("rect")[0];

        // The Width attribute is an SVGLength object.
        SVGLength width = rect.Width;

        // 1. The numeric value in user units (pixels by default).
        Console.WriteLine($"Width (user units) : {width.Value}");

        // 2. The original string as it appeared in the file.
        Console.WriteLine($"Width (as string)  : {width.ValueAsString}");

        // 3. The unit type – a ushort that corresponds to an SVG_LENGTHTYPE_* constant.
        ushort unitType = width.UnitType;
        Console.WriteLine($"Width unit type    : {unitType}");

        // Simple interpretation of a few common unit‑type constants.
        // (The actual constant values are defined by the SVG DOM; here we just show the idea.)
        switch (unitType)
        {
            case 1: // SVG_LENGTHTYPE_NUMBER (user units)
                Console.WriteLine("Unit: user units (px)");
                break;
            case 2: // SVG_LENGTHTYPE_PERCENTAGE
                Console.WriteLine("Unit: percentage");
                break;
            case 3: // SVG_LENGTHTYPE_CM
                Console.WriteLine("Unit: centimeters");
                break;
            default:
                Console.WriteLine("Unit: other/unknown");
                break;
        }
    }
}
