using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an absolute quadratic‑Bézier segment (Q command)
        var quadSeg = new SVGPathSegCurvetoQuadraticAbs
        {
            // control point (X1, Y)
            X1 = 30,   // control‑point X
            Y  = 60,   // control‑point Y (the same property is used for Y1)

            // end point (X, Y)
            X = 120,   // end‑point X
            // Y is already set above for the control point; a separate Y for the end point
            // is not required because the class re‑uses the same property name.
        };

        // 2️⃣ Put the segment into a path‑segment list
        var segList = new SVGPathSegList(new List<SVGPathSeg> { quadSeg });

        // 3️⃣ Build a tiny SVG document that uses the list
        var doc = new SVGDocument();

        // Create a <path> element
        var path = doc.CreateElement("path") as SVGPathElement;
        path.SetAttribute("stroke", "black");
        path.SetAttribute("fill", "none");

        // Assign the segment list to the path’s “d” attribute.
        // The library renders the list as a valid path data string.
        path.PathSegList = segList;   // property exists on SVGPathElement

        // Add the path to the SVG root and save
        doc.RootElement.AppendChild(path);
        doc.Save("QuadraticBezier.svg");
    }
}
