using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Add a <path> element to the document.
        var path = new SVGPathElement(svgDoc);
        svgDoc.Root.AppendChild(path);

        // 3. Create an absolute quadratic‑Bézier segment (Q command).
        var quadSeg = new SVGPathSegCurvetoQuadraticAbs();

        // 4. Set the end‑point coordinates.
        quadSeg.X  = 150f;   // ← absolute X coordinate (what X property does)
        quadSeg.Y  = 80f;    // absolute Y coordinate (also available)
        quadSeg.X1 = 100f;   // absolute X coordinate of the control point

        // 5. Add the segment to the path’s segment list.
        path.PathSegList.Add(quadSeg);

        // 6. Save the SVG file.
        svgDoc.Save("quadratic_curve.svg");
    }
}
