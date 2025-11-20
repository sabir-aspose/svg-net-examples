using System;
using Aspose.Svg;                     // Core SVG API
using Aspose.Svg.Dom;                 // DOM types (SVGDocument, SVGPolylineElement)

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <polyline> element (tag name is "polyline")
        var polyline = (SVGPolylineElement)doc.GetElementsByTagName("polyline")[0];

        // 3. Access the static points list
        var staticPoints = polyline.Points;          // SVGPointList
        Console.WriteLine("Static points:");
        foreach (var pt in staticPoints)
            Console.WriteLine($"  ({pt.X}, {pt.Y})");

        // 4. Access the animated points list (same as static if no animation)
        var animatedPoints = polyline.AnimatedPoints; // SVGPointList
        Console.WriteLine("Animated points:");
        foreach (var pt in animatedPoints)
            Console.WriteLine($"  ({pt.X}, {pt.Y})");
    }
}
