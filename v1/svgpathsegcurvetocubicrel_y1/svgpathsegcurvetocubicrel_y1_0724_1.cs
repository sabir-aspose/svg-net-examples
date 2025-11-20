using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document with an empty <path> element
        var doc = new SVGDocument();
        var path = new SVGPathElement(doc);
        doc.Root.AppendChild(path);

        // 2. Build a cubic‑Bézier relative segment (c command)
        var cubic = new SVGPathSegCurvetoCubicRel
        {
            // First control point (relative to current point)
            X1 = 30f,          // relative X of first control point
            Y1 = 10f,          // <-- the property you asked about

            // Second control point
            X2 = 60f,
            Y2 = 20f,

            // End point of the segment
            X  = 80f,
            Y  = 0f
        };

        // 3. Add the segment to the path's segment list
        path.PathSegList.Add(cubic);

        // 4. Save the SVG
        doc.Save("cubic-relative.svg");
        Console.WriteLine("SVG saved.");
    }
}
