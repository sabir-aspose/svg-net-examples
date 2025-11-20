using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new document)
        var doc = new SVGDocument("input.svg");   // replace with your file
        // If you want a fresh document:
        // var doc = new SVGDocument();

        // 2. Get the first <path> element
        var pathElement = (SVGPathElement)doc.RootElement.GetElementsByTagName("path")[0];

        // 3. Obtain the segment list of that path
        SVGPathSegList segList = pathElement.PathSegList;

        // 4. Create a new relative quadratic‑Bézier segment
        var quadSeg = new SVGPathSegCurvetoQuadraticRel();

        // 5. Set the control‑point (relative) and the end‑point (relative)
        quadSeg.X1 = 30f;   // ← relative X of the control point
        quadSeg.Y1 = 10f;   // ← relative Y of the control point
        quadSeg.X  = 60f;   // ← relative X of the end point
        quadSeg.Y  = 0f;    // ← relative Y of the end point

        // 6. Append the new segment to the path
        segList.AppendItem(quadSeg);

        // 7. Save the modified SVG
        doc.Save("output.svg");
    }
}
