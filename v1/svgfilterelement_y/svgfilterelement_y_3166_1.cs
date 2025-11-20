using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an existing SVG that contains a <filter> element
        var doc = new SVGDocument("input.svg");

        // Find the first <filter> element in the document
        var filter = (SVGFilterElement)doc.GetElementsByTagName("filter")[0];

        // Read the current Y value (as an SVGAnimatedLength)
        SVGAnimatedLength yAnim = filter.Y;
        Console.WriteLine($"Original filter Y: {yAnim.BaseVal.Value} {yAnim.BaseVal.UnitType}");

        // Change the Y coordinate to 20 px
        yAnim.BaseVal.Value = 20;
        yAnim.BaseVal.UnitType = SVGUnitTypes.SVG_UNIT_TYPE_PX; // optional if already px

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
