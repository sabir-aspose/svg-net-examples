using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <path> element to the document
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Build a cubic‑Bézier segment (relative "c" command)
        var cubic = new SVGPathSegCurvetoCubicRel
        {
            // first control point (relative to current point)
            X1 = 30f,
            Y1 = 0f,

            // second control point – Y2 is the vertical offset we are interested in
            X2 = 60f,
            Y2 = 40f,   // ← relative Y for the second control point

            // end point of the curve
            X  = 100f,
            Y  = 0f
        };

        // 4. Add the segment to the path’s segment list
        path.PathSegList.Add(cubic);

        // 5. Save the SVG (optional – just to see the result)
        doc.Save("cubic_curve.svg");
        Console.WriteLine("SVG saved with a relative cubic Bézier segment.");
    }
}
