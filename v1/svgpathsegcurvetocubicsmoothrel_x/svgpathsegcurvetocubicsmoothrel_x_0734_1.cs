using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <path> element.
        // (The file can be empty – we will add a path ourselves.)
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // Create a new <path> element.
        var path = (SVGPathElement)doc.CreateElement("path");
        root.AppendChild(path);

        // 2. Create a relative smooth cubic‑bezier segment (s command).
        //   x , y   – relative end point
        //   x2, y2  – relative second control point
        SVGPathSegCurvetoCubicSmoothRel seg = 
            path.CreateSVGPathSegCurvetoCubicSmoothRel(
                x:  30f,   // end point X offset
                y:  0f,    // end point Y offset
                x2: 20f,   // second control point X offset
                y2: -20f); // second control point Y offset

        // 3. Read the current X value.
        Console.WriteLine($"Initial X (relative): {seg.X}");

        // 4. Change the X value – move the end point 10 units further right.
        seg.X = seg.X + 10f;
        Console.WriteLine($"Modified X (relative): {seg.X}");

        // 5. Add the segment to the path’s segment list.
        path.PathSegList.AppendItem(seg);

        // 6. Save the SVG to see the effect.
        doc.Save("output.svg");
    }
}
