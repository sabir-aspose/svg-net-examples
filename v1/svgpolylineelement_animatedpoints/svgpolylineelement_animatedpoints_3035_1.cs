using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <polyline> with an <animate> on its points attribute
        var doc = new SVGDocument("polyline-animated.svg");

        // Find the first <polyline> element
        var polyline = (SVGPolylineElement)doc.RootElement.GetElementsByTagName("polyline")[0];

        // 1. Static points (the base value defined in the SVG)
        SVGPointList basePoints = polyline.Points;
        Console.WriteLine("Base points count: " + basePoints.Count);

        // 2. Animated points – will reflect the current animated state
        SVGPointList animatedPoints = polyline.AnimatedPoints;
        Console.WriteLine("Animated points count: " + animatedPoints.Count);

        // Show the first animated coordinate (if any)
        if (animatedPoints.Count > 0)
        {
            var p = animatedPoints[0];
            Console.WriteLine($"First animated point: ({p.X}, {p.Y})");
        }
    }
}
