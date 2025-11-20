using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG document
        var doc = new SVGDocument("input.svg");

        // 2. Get the first <path> element in the document
        var pathElement = (SVGPathElement)doc.GetElementsByTagName("path")[0];

        // 3. The PathSegList holds all individual path commands
        SVGPathSegList segList = pathElement.PathSegList;

        // 4. Find the first quadratic‑relative segment (command 'q')
        SVGPathSegCurvetoQuadraticRel quadSeg = null;
        foreach (var seg in segList)
        {
            if (seg is SVGPathSegCurvetoQuadraticRel q)
            {
                quadSeg = q;
                break;
            }
        }

        if (quadSeg == null)
        {
            Console.WriteLine("No quadratic‑relative segment found.");
            return;
        }

        // 5. Change the relative X coordinate of the end point
        //    (move the curve 40 units to the right)
        quadSeg.X = quadSeg.X + 40f;   // X is a float

        // 6. Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with updated quadratic‑relative X coordinate.");
    }
}
