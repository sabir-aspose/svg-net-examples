using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;   // contains SVGFEMergeElement

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <filter> with an <feMerge> primitive.
        // (Replace "sample.svg" with the path to your file.)
        var doc = new SVGDocument("sample.svg");

        // Locate the first <filter> element.
        var filter = (SVGFilterElement)doc.RootElement
                                          .GetElementsByTagName("filter")[0];

        // Inside the filter, locate the <feMerge> element.
        var feMerge = (SVGFEMergeElement)filter
                                          .GetElementsByTagName("feMerge")[0];

        // Read the height attribute via the Height property.
        SVGAnimatedLength animatedHeight = feMerge.Height;

        // The BaseVal gives the actual numeric value and its unit.
        float heightValue = animatedHeight.BaseVal.Value;
        LengthUnitType unit = animatedHeight.BaseVal.UnitType;

        Console.WriteLine($"<feMerge> height = {heightValue} ({unit})");
    }
}
