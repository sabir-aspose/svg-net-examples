using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Add a <path> element to the document
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Build a list of path segments
        var segList = new SVGPathSegList();

        // Move to the start point (absolute)
        var move = path.CreateSVGPathSegMovetoAbs(50f, 50f);
        segList.Add(move);

        // Relative cubic‑Bezier curve – parameters are placeholders
        // (replace with the actual signature, e.g., x, y, x1, y1, x2, y2)
        var cubic = path.CreateSVGPathSegCurvetoCubicRel(
            /* x */ 30f,   // relative end‑point X
            /* y */ 0f,    // relative end‑point Y
            /* x1 */ 10f,  // relative first control point X
            /* y1 */ -20f, // relative first control point Y
            /* x2 */ 20f,  // relative second control point X
            /* y2 */ 20f   // relative second control point Y
        );
        segList.Add(cubic);

        // Close the path
        var close = path.CreateSVGPathSegClosePath();
        segList.Add(close);

        // 4. Assign the segment list to the <path> element
        path.PathSegList = segList;

        // 5. Save the SVG
        doc.Save("cubic_curve.svg");
    }
}
