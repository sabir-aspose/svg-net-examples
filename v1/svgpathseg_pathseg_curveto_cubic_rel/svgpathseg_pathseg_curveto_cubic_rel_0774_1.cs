using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <path> element to the document
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Create a relative cubic‑Bezier segment (the “c” command)
        var cubicSeg = new SVGPathSegCurvetoCubicRel();

        // 4. Set the relative coordinates
        //    (control point 1) (control point 2) (end point)
        cubicSeg.X1 = 30;   // Δx of first control point
        cubicSeg.Y1 = 0;    // Δy of first control point (not shown in docs but exists)
        cubicSeg.X2 = 60;   // Δx of second control point
        cubicSeg.Y2 = 40;   // Δy of second control point (not shown in docs but exists)
        cubicSeg.X  = 100;  // Δx of the end point
        cubicSeg.Y  = 0;    // Δy of the end point (not shown in docs but exists)

        // 5. Append the segment to the path’s segment list
        path.PathSegList.AppendItem(cubicSeg);

        // 6. Verify the segment type
        if (cubicSeg.PathSegType == SVGPathSeg.PATHSEG_CURVETO_CUBIC_REL)
        {
            Console.WriteLine("Segment is a relative cubic Bézier (c) command.");
        }

        // (Optional) Save the SVG to see the result
        doc.Save("relative_cubic.svg");
    }
}
