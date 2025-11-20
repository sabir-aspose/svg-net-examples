using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a polygon with an <animate> on its points.
        var doc = new SVGDocument("polygon-animated.svg");

        // 2. Find the first <polygon> element.
        var polygon = (SVGPolygonElement)doc.GetElementsByTagName("polygon")[0];

        // 3. The polygon implements ISVGAnimatedPoints.
        var animatedPoints = ((ISVGAnimatedPoints)polygon).AnimatedPoints;

        // 4. Print the current (animated) coordinates.
        Console.WriteLine("Current animated points:");
        foreach (var pt in animatedPoints)
        {
            // SVGPoint exposes X and Y as double.
            Console.WriteLine($"  ({pt.X}, {pt.Y})");
        }

        // 5. For comparison, the static (base) points are available via Points.
        var basePoints = ((ISVGAnimatedPoints)polygon).Points;
        Console.WriteLine("\nBase (static) points:");
        foreach (var pt in basePoints)
        {
            Console.WriteLine($"  ({pt.X}, {pt.Y})");
        }
    }
}
