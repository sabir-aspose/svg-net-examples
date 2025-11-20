using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;   // usually where filter elements live

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <feFlood> filter primitive
        var doc = new SVGDocument("input.svg");

        // Find the first <feFlood> element (type may be SVGFEFloodElement)
        var flood = doc.GetElementsByTagName("feFlood")[0] as SVGFEFloodElement;
        if (flood == null)
        {
            Console.WriteLine("No <feFlood> element found.");
            return;
        }

        // Example usage of the X property (type depends on the API)
        // Assume X is an SVGAnimatedLength – you can read its base value:
        var xValue = flood.X.BaseVal.Value;   // <-- adjust according to real type
        Console.WriteLine($"Current X = {xValue}");

        // Modify the X coordinate (if writable)
        flood.X.BaseVal.Value = 20;   // set new X position
        Console.WriteLine("X coordinate updated.");

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
