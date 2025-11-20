using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <polygon> element.
        var doc = new SVGDocument("sample.svg");

        // Find the first <polygon> element.
        var polygon = (SVGPolygonElement)doc.GetElementsByTagName("polygon")[0];

        // The polygon implements ISVGAnimatedPoints.
        var animatedPoints = (ISVGAnimatedPoints)polygon;

        // Get the static list of points (the value of the 'points' attribute).
        SVGPointList basePoints = animatedPoints.Points;

        // Print each point (x, y) to the console.
        Console.WriteLine("Base points of the polygon:");
        foreach (var pt in basePoints)
        {
            Console.WriteLine($"  ({pt.X}, {pt.Y})");
        }

        // Example modification: add a new point to the static list.
        basePoints.Add(new SVGPoint(50, 150));

        // Save the modified SVG.
        doc.Save("sample_modified.svg");
    }
}
