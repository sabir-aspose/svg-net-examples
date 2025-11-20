using System;
using Aspose.Svg;                     // core Aspose.SVG namespace
using Aspose.Svg.Dom;                 // DOM classes (SVGDocument, etc.)

class Program
{
    static void Main()
    {
        // 1. Load an SVG file that contains a geometric element (e.g. <polygon>).
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first geometry element – here we use a polygon.
        //    SVGPolygonElement derives from SVGGeometryElement.
        var polygon = doc.RootElement.GetElementsByTagName("polygon")[0] 
                      as SVGPolygonElement;

        if (polygon == null)
        {
            Console.WriteLine("No polygon element found.");
            return;
        }

        // 3. Cast to SVGGeometryElement (optional – polygon already is one).
        SVGGeometryElement geometry = polygon;

        // 4. Get the equivalent path representation.
        SVGPathSegList pathSegments = geometry.GetEquivalentPath();

        // 5. Show basic information about the path.
        Console.WriteLine($"Path contains {pathSegments.Length} segments.");
        foreach (var seg in pathSegments)
        {
            Console.WriteLine($"  {seg.GetType().Name}");
        }
    }
}
