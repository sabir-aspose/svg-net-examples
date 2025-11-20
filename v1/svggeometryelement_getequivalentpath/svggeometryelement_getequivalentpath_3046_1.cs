using System;
using Aspose.Svg;                     // Core SVG API
using Aspose.Svg.Dom;                // DOM classes
using Aspose.Svg.Path;               // Path‑segment classes

class Program
{
    static void Main()
    {
        // Load an SVG file that contains a <rect> element
        var doc = new SVGDocument("sample.svg");

        // Find the first geometry element (here a rectangle)
        SVGGeometryElement geom = doc.RootElement
                                      .GetElementsByTagName("rect")[0] as SVGGeometryElement;

        // Convert the rectangle to an equivalent path‑segment list
        SVGPathSegList pathSegments = geom.GetEquivalentPath();

        // Output each segment type (letter) to the console
        foreach (var seg in pathSegments)
        {
            // All path‑segment classes expose PathSegTypeAsLetter
            Console.WriteLine(seg.PathSegTypeAsLetter);
        }
    }
}
