using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a <path> element that will hold our curve.
        var path = (SVGPathElement)doc.CreateElement("path");

        // 3. Build a quadratic‑Bézier segment (absolute Q command).
        var quadSeg = new SVGPathSegCurvetoQuadraticAbs
        {
            // Control point (X1, Y1)
            X1 = 40f,
            Y1 = 20f,          // <-- the property we are interested in

            // End point (X, Y)
            X  = 120f,
            Y  = 80f
        };

        // 4. Add the segment to the path’s segment list.
        path.PathSegList.AppendItem(quadSeg);

        // 5. Optionally give the path a stroke so it is visible.
        path.SetAttribute("stroke", "black");
        path.SetAttribute("fill", "none");

        // 6. Insert the path into the SVG root and save the file.
        doc.RootElement.AppendChild(path);
        doc.Save("quadratic_curve.svg");

        Console.WriteLine("SVG file created – check the Y1 value (20) of the control point.");
    }
}
