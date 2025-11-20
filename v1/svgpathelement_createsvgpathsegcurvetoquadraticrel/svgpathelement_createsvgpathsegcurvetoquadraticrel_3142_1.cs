using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new <path> element.
        var path = new SVGPathElement();

        // 2. Build a relative quadratic‑Bezier segment:
        //    control point (dx1, dy1) = (30, -20)
        //    end point      (dx , dy ) = (80,   0)
        SVGPathSegCurvetoQuadraticRel quadSeg =
            path.CreateSVGPathSegCurvetoQuadraticRel(
                x:  80f,   // relative X of the end point
                y:   0f,   // relative Y of the end point
                x1: 30f,   // relative X of the control point
                y1:-20f);  // relative Y of the control point

        // 3. Put the segment into a segment list.
        var segList = new SVGPathSegList(new SVGPathSeg[] { quadSeg });

        // 4. Attach the list to the path element.
        //    (The SVGPathElement class exposes a PathSegList property in the API.)
        path.PathSegList = segList;

        // 5. (Optional) Save the SVG document to see the result.
        var doc = new SVGDocument();
        doc.RootElement.AppendChild(path);
        doc.Save("quadratic.svg");
    }
}
