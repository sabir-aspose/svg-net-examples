using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Create a <path> element.
        var path = doc.CreateElement("path") as SVGPathElement;

        // 3. Build a cubic‑Bézier relative segment (c command).
        //    The segment starts from the current point (0,0) and
        //    uses relative coordinates for its control points and end point.
        var cubic = new SVGPathSegCurvetoCubicRel
        {
            // First control point (relative to current point)
            X1 = 30f,   // ← moves the first control point 30 units to the right
            Y1 = 0f,

            // Second control point
            X2 = 60f,
            Y2 = 40f,

            // End point of the curve
            X  = 100f,
            Y  = 0f
        };

        // 4. Put the segment into a path‑segment list.
        var segList = new SVGPathSegList(new List<SVGPathSeg> { cubic });

        // 5. Assign the list to the path's "d" attribute.
        path.PathSegList = segList;

        // 6. Add the path to the SVG document.
        doc.RootElement.AppendChild(path);

        // 7. Save the SVG (optional – just to see the result).
        doc.Save("cubic_relative.svg");
    }
}
