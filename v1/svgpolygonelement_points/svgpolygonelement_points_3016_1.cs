using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file that contains a <polygon> element.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <polygon> element in the document.
        //    (Any other way of locating the element – by id, class, etc. – works as well.)
        var polygon = (SVGPolygonElement)doc.RootElement
                                            .GetElementsByTagName("polygon")[0];

        // 3. Get the static list of points.
        SVGPointList points = polygon.Points;

        // 4. Output the number of vertices and each coordinate.
        Console.WriteLine($"Polygon has {points.Count} points:");
        for (int i = 0; i < points.Count; i++)
        {
            var pt = points[i];
            Console.WriteLine($"  Point {i + 1}: ({pt.X}, {pt.Y})");
        }

        // 5. (Optional) Add a new vertex to the static list.
        //    The list is mutable – you can modify it before saving the document.
        points.AppendItem(new SVGPoint(50, 150));

        // 6. Save the modified SVG.
        doc.Save("sample_modified.svg");
    }
}
