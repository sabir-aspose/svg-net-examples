using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <path> element to the document.
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Create the first segment – a simple absolute lineto (just to have a predecessor).
        var lineSeg = path.CreateSVGPathSegLinetoAbs(50f, 0f);

        // 4. Create the smooth quadratic‑Bezier segment (absolute).
        //    This will generate a “T 100 100” command.
        var quadSmoothSeg = path.CreateSVGPathSegCurvetoQuadraticSmoothAbs(100f, 100f);

        // 5. Build a segment list that contains the two segments.
        var segList = new SVGPathSegList(new SVGPathSeg[] { lineSeg, quadSmoothSeg });

        // 6. Assign the list to the path’s “d” attribute.
        //    The ToString() of SVGPathSegList produces a valid path‑data string.
        path.SetAttribute("d", segList.ToString());

        // 7. Save the SVG (optional – just to see the result).
        doc.Save("smooth-quadratic.svg");
    }
}
