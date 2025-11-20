using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new one)
        var document = new SVGDocument("input.svg");

        // 2. Find the first <path> element (for demo purposes)
        var pathElement = (SVGPathElement)document.RootElement.GetElementsByTagName("path")[0];

        // 3. Create a relative smooth quadratic‑Bezier segment:
        //    Move 30 units right and 15 units down from the current point.
        SVGPathSegCurvetoQuadraticSmoothRel smoothSeg =
            pathElement.CreateSVGPathSegCurvetoQuadraticSmoothRel(30f, 15f);

        // 4. (Optional) Change the coordinates after creation
        smoothSeg.X = 40f;   // now 40 units right
        smoothSeg.Y = 20f;   // now 20 units down

        // 5. Append the new segment to the path’s segment list
        //    (SVGPathSegList has a constructor that accepts IEnumerable<SVGPathSeg>)
        var newList = new SVGPathSegList(pathElement.PathSegList);
        newList.Add(smoothSeg);
        pathElement.PathSegList = newList;

        // 6. Save the modified SVG
        document.Save("output.svg");
    }
}
