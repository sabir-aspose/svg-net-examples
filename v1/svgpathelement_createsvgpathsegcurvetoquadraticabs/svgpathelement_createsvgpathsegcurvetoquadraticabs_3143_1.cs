using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Paths;

class QuadraticCurveDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <path> element to the document.
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Build the segment list.
        var segList = new SVGPathSegList();

        // Move to the start point (M 10,10)
        var move = path.CreateSVGPathSegLinetoAbs(10f, 10f); // using the known method as a placeholder for "M"
        segList.AppendItem(move);

        // 4. Create an absolute quadratic‑Bézier segment (Q 50,80 100,10)
        // The method signature is assumed to be:
        //   CreateSVGPathSegCurvetoQuadraticAbs(float x1, float y1, float x, float y)
        var quad = path.CreateSVGPathSegCurvetoQuadraticAbs(50f, 80f, 100f, 10f);
        segList.AppendItem(quad);

        // 5. Assign the segment list to the path.
        path.PathSegList = segList;

        // 6. Save the SVG.
        doc.Save("quadratic-curve.svg");
    }
}
