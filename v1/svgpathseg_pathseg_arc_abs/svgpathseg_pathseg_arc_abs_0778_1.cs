using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // Load an SVG that contains an absolute arc (A) command.
        var doc = new SVGDocument("arc_example.svg");

        // Get the first <path> element.
        var pathElement = (SVGPathElement)doc.GetElementsByTagName("path")[0];

        // The list that mirrors the “d” attribute.
        SVGPathSegList segList = pathElement.PathSegList;

        // Walk through the segments and find absolute arcs.
        foreach (SVGPathSeg seg in segList)
        {
            if (seg.PathSegType == SVGPathSeg.PATHSEG_ARC_ABS)
            {
                Console.WriteLine(
                    $"Found absolute arc – command letter: '{seg.PathSegTypeAsLetter}'");
                // Here you could cast to a more specific type (e.g., SVGPathSegArcAbs)
                // and read its arc‑specific parameters if needed.
            }
        }
    }
}
