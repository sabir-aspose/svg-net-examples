using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // contains SVGFEFloodElement
using Aspose.Svg.DataTypes;        // contains SVGAnimatedLength

class Program
{
    static void Main()
    {
        // Load an SVG that already contains a filter with an <feFlood> element.
        // (Replace "sample.svg" with the path to your file.)
        var document = new SVGDocument("sample.svg");

        // Find the first <feFlood> element inside the document.
        // The exact way you locate the element depends on your SVG;
        // here we use a simple query that is supported by Aspose.SVG.
        var flood = (SVGFEFloodElement)document.GetElementsByTagName("feFlood")[0];

        // Read the animated length that represents the 'y' attribute.
        SVGAnimatedLength yLength = flood.Y;

        // The SVGAnimatedLength overrides ToString(), so we can print it directly.
        Console.WriteLine($"<feFlood> y attribute = {yLength}");

        // If you need the numeric value, you can inspect the BaseVal property
        // (available on SVGAnimatedLength) – it returns an SVGLength.
        // Example (uncomment if you need the raw number):
        // Console.WriteLine($"Value = {yLength.BaseVal.Value} {yLength.BaseVal.UnitType}");
    }
}
