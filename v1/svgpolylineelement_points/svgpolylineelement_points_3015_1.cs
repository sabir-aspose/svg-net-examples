using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG file that contains a <polyline> element
        var doc = new SVGDocument("sample.svg");

        // Find the first <polyline> element in the document
        var polyline = (SVGPolylineElement)doc.RootElement
                                               .GetElementsByTagName("polyline")[0];

        // Access the static list of points
        SVGPointList points = polyline.Points;

        // Print each point (X,Y) to the console
        Console.WriteLine("Polyline points:");
        foreach (var pt in points)
        {
            Console.WriteLine($"  ({pt.X}, {pt.Y})");
        }

        // (Optional) modify a point – the list is mutable
        if (points.Count > 0)
        {
            points[0].X += 10;   // shift the first point 10 units right
            points[0].Y += 5;    // shift the first point 5 units down
        }

        // Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
