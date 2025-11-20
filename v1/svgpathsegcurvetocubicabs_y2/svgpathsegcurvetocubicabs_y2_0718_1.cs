using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("input.svg");

        // 2. Find the first <path> element
        var pathElement = (SVGPathElement)doc.GetElementsByTagName("path")[0];

        // 3. Get the list of path segments
        SVGPathSegList segList = pathElement.PathSegList;

        // 4. Locate the first absolute cubic‑bezier segment (type 'C')
        SVGPathSegCurvetoCubicAbs cubicSeg = null;
        foreach (var seg in segList)
        {
            if (seg.PathSegTypeAsLetter == "C")
            {
                cubicSeg = (SVGPathSegCurvetoCubicAbs)seg;
                break;
            }
        }

        if (cubicSeg == null)
        {
            Console.WriteLine("No absolute cubic‑bezier segment found.");
            return;
        }

        // 5. Read the current Y2 value (second control‑point Y)
        float originalY2 = cubicSeg.Y2;   // <-- the property in question
        Console.WriteLine($"Original Y2 = {originalY2}");

        // 6. Modify Y2 to pull the curve upward by 20 units
        cubicSeg.Y2 = originalY2 - 20f;

        // 7. Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with updated Y2.");
    }
}
