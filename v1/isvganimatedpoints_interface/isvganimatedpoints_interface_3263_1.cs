using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Dom.Svg.Path;   // for SVGPointList

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <polygon> (or <polyline>) element.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first polygon element.
        var polygon = doc.RootElement.GetElementsByTagName("polygon")[0] as SVGPolygonElement;

        // 3. Cast the element to ISVGAnimatedPoints.
        var animatedPoints = polygon as ISVGAnimatedPoints;
        if (animatedPoints == null) return;

        // 4. Read the static points.
        Console.WriteLine("Base points:");
        foreach (var p in animatedPoints.Points)
            Console.WriteLine($"  ({p.X}, {p.Y})");

        // 5. Add a new point to the list (modifies the SVG element).
        animatedPoints.Points.Add(new SVGPoint(50, 150));

        // 6. Read the animated points – will show the same list because we have no animation.
        Console.WriteLine("\nAnimated points after modification:");
        foreach (var p in animatedPoints.AnimatedPoints)
            Console.WriteLine($"  ({p.X}, {p.Y})");

        // 7. Save the modified SVG (optional).
        doc.Save("sample_modified.svg");
    }
}
