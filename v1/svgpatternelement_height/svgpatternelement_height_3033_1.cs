using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <pattern> element
        var doc = new SVGDocument("pattern-example.svg");

        // 2. Find the first <pattern> element
        var pattern = (SVGPatternElement)doc.GetElementsByTagName("pattern")[0];

        // 3. Access the Height property (SVGAnimatedLength)
        SVGAnimatedLength heightAnim = pattern.Height;

        // 4. The static (base) length value is stored in BaseVal.
        //    BaseVal is an SVGLength – we can read its numeric value and unit.
        var baseLength = heightAnim.BaseVal;
        Console.WriteLine($"Pattern height = {baseLength.Value}{baseLength.UnitType}");

        // 5. (Optional) Change the height at runtime
        baseLength.Value = 120;          // new numeric value
        baseLength.UnitType = SVGUnitTypes.SvgUnitTypeUserSpaceOnUse; // keep same unit
        Console.WriteLine($"New pattern height = {baseLength.Value}{baseLength.UnitType}");
    }
}
