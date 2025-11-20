using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.DataTypes;   // for CoordinateUnits

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <pattern> element with objectBoundingBox units.
        var patternBuilder = new SVGPatternElementBuilder()
                                 .PatternUnits(CoordinateUnits.ObjectBoundingBox)   // <pattern patternUnits="objectBoundingBox">
                                 .PatternContentUnits(CoordinateUnits.UserSpaceOnUse); // optional, just for demo

        // 3. Append the built pattern to the <defs> section.
        var defs = doc.RootElement.AppendChild(doc.CreateElement("defs"));
        var pattern = (SVGPatternElement)defs.AppendChild(patternBuilder.Build());

        // 4. Read back the PatternUnits value via the SVGPatternElement API.
        var unitsEnum = pattern.PatternUnits.BaseVal; // SVGAnimatedEnumeration → SVGUnitTypes enum
        Console.WriteLine($"PatternUnits = {unitsEnum}");   // prints "objectBoundingBox"
    }
}
