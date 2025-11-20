using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // Load an SVG file that contains a <path> with a quadratic curve (Q)
        var doc = new SVGDocument("sample.svg");

        // Find the first <path> element
        var path = (SVGPathElement)doc.GetElementsByTagName("path")[0];

        // The PathData holds the list of segments (SVGPathSegList)
        SVGPathSegList segList = path.PathData.Segments;

        // Locate a quadratic‑curve‑to‑absolute segment (Q)
        foreach (var seg in segList)
        {
            if (seg is SVGPathSegCurvetoQuadraticAbs quadSeg)
            {
                // Read the current Y coordinate
                Console.WriteLine($"Original Y = {quadSeg.Y}");

                // Move the end point 20 units down
                quadSeg.Y += 20f;

                Console.WriteLine($"Modified Y = {quadSeg.Y}");
                break; // we handled the first quadratic segment
            }
        }

        // Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
