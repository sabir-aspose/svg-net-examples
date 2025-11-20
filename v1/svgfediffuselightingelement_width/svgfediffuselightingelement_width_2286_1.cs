using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // contains SVGFEDiffuseLightingElement

class Program
{
    static void Main()
    {
        // Load an SVG that contains a filter with <feDiffuseLighting>
        var doc = new SvgDocument("sample.svg");

        // Find the first <filter> element (you can also search by id)
        var filter = (SvgFilterElement)doc.RootElement.GetElementsByTagName("filter")[0];

        // Inside the filter, get the <feDiffuseLighting> primitive
        var feDiffuse = (SVGFEDiffuseLightingElement)filter
                         .GetElementsByTagName("feDiffuseLighting")[0];

        // Read the width attribute via the Width property
        SVGAnimatedLength width = feDiffuse.Width;

        // The SVGAnimatedLength exposes a BaseVal (the static value) that
        // contains the numeric value and the unit type.
        var baseVal = width.BaseVal;
        Console.WriteLine($"feDiffuseLighting width = {baseVal.Value}{baseVal.UnitType}");
    }
}
