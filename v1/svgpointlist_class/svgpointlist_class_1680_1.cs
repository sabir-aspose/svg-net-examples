using System;
using Aspose.Svg;                     // Core SVG API
using Aspose.Svg.Dom;                 // DOM interfaces
using Aspose.Svg.DataTypes;           // SVGPoint, SVGPointList

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <polygon> element.
        var doc = new SVGDocument("sample.svg");

        // Find the first polygon (or any element that implements ISVGAnimatedPoints).
        var polygon = (ISVGAnimatedPoints)doc.RootElement.GetElementsByTagName("polygon")[0];

        // The existing list of points.
        SVGPointList points = polygon.Points;

        Console.WriteLine("Original points: " + points.ToString());

        // Create a new point (0,0) using the SVGDOM factory.
        SVGPoint newPt = doc.RootElement.OwnerDocument.CreateSVGPoint();
        newPt.X = 150;
        newPt.Y = 75;

        // Append the new point to the list.
        points.AppendItem(newPt);

        // Replace the first point with a different coordinate.
        SVGPoint replacement = doc.RootElement.OwnerDocument.CreateSVGPoint();
        replacement.X = 10;
        replacement.Y = 10;
        points.ReplaceItem(replacement, 0);

        // Remove the second point (if it exists).
        if (points.NumberOfItems > 1)
            points.RemoveItem(1);

        Console.WriteLine("Modified points: " + points.ToString());

        // Save the changed SVG.
        doc.Save("sample_modified.svg");
    }
}
