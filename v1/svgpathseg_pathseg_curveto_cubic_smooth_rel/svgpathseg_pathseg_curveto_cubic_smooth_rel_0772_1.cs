using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Create a <path> element that will hold the geometry.
        var path = new SvgPathElement(doc);

        // 3. Build the path data.
        //    • The path starts at the current point (0,0) – we directly add a relative smooth cubic curve.
        //    • x2, y2 – second control point (relative to the current point)
        //    • x,  y  – end point of the curve (relative to the current point)
        var builder = new PathBuilder();
        builder.Sr(30, 0,   // second control point (30,0) relative
                   60, 40); // end point (60,40) relative

        // 4. Assign the generated path data string to the <path> element.
        //    PathBuilder.ToString() returns the SVG path‑data (e.g. "s30,0 60,40").
        path.PathData = builder.ToString();

        // 5. Add the path to the document and save.
        doc.Root.AppendChild(path);
        doc.Save("SmoothCubic.svg");

        // -------------------------------------------------------------
        // 6. Demonstrate how to recognise the segment type later.
        //    (Assume the path has been parsed back – here we just use the same builder.)
        var seg = builder.GetSegments()[0];               // first (and only) segment
        bool isSmoothCubicRel = seg.PathSegType == SVGPathSeg.PATHSEG_CURVETO_CUBIC_SMOOTH_REL;

        System.Console.WriteLine(
            $"Segment is relative smooth cubic: {isSmoothCubicRel}");
    }
}
