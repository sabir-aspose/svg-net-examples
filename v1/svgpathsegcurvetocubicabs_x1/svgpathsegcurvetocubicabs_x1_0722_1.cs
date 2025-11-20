using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Add a <path> element.
        var path = doc.CreateElement("path") as SVGPathElement;
        doc.RootElement.AppendChild(path);

        // 3. Build a cubic‑Bezier segment (C) and set its coordinates.
        var cubic = new SVGPathSegCurvetoCubicAbs
        {
            // first control point (absolute)
            X1 = 50,   // ← X1 moves the first control point horizontally
            Y1 = 10,

            // second control point (absolute)
            X2 = 150,
            Y2 = 90,

            // end point of the curve (absolute)
            X  = 200,
            Y  = 0
        };

        // 4. Assign the segment to the path’s segment list.
        var segList = new SVGPathSegList();
        segList.Add(cubic);
        path.PathSegList = segList;

        // 5. Save the SVG (optional – just to see the result).
        doc.Save("cubic.svg");
        Console.WriteLine("SVG with cubic Bézier curve created.");
    }
}
