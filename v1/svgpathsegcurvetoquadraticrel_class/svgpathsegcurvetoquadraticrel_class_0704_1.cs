using Aspose.Svg;                // Core SVG API
using Aspose.Svg.Paths;          // Path‑segment types

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a <path> element that will hold the geometry.
        var path = (SVGPathElement)doc.CreateElement("path");

        // 3. Build a relative quadratic‑Bézier segment:
        //    - end point  (dx = 30, dy = 30)
        //    - control point (dx = 15, dy = 0)
        SVGPathSegCurvetoQuadraticRel quadSeg =
            path.CreateSVGPathSegCurvetoQuadraticRel(30f, 30f, 15f, 0f);

        // 4. Put the segment into a segment list.
        var segList = new SVGPathSegList(new[] { quadSeg });

        // 5. Attach the list to the path element.
        //    (The property that holds the list is called PathSegList in the API.)
        path.PathSegList = segList;

        // 6. Add the path to the document root and save.
        doc.RootElement.AppendChild(path);
        doc.Save("quadratic_curve.svg");
    }
}
