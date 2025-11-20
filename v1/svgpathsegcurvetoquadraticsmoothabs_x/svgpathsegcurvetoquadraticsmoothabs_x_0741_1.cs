using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create the absolute smooth‑quadratic‑curve segment (T command)
        var smoothQuad = new SVGPathSegCurvetoQuadraticSmoothAbs
        {
            // Set the absolute end‑point of the curve
            X = 150f,   // <-- SVGPathSegCurvetoQuadraticSmoothAbs.X
            Y = 80f    // absolute Y coordinate (same pattern as X)
        };

        // 2. Build a path segment list – start with a MoveTo, then the smooth curve
        var moveTo = new SVGPathSegMovetoAbs { X = 50f, Y = 50f };
        SVGPathSegList segList = new SVGPathSegList(new SVGPathSeg[] { moveTo, smoothQuad });

        // 3. Create an SVG document and a <path> element that uses the list
        var doc = new SVGDocument();
        var path = (SVGPathElement)doc.CreateElement("path");
        path.PathSegList = segList;               // assign the segment list
        path.SetAttribute("stroke", "black");     // visual style
        path.SetAttribute("fill", "none");

        // 4. Add the path to the SVG root and save
        doc.RootElement.AppendChild(path);
        doc.Save("smooth-quadratic.svg");
    }
}
