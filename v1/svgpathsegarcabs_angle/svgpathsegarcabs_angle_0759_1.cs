using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a <path> element that will hold the arc.
        var path = new SVGPathElement();
        doc.RootElement.AppendChild(path);

        // 3. Build an absolute arc‑to segment (A command).
        var arc = new SVGPathSegArcAbs
        {
            // Radii of the ellipse that defines the arc
            R1 = 80f,               // x‑axis radius
            R2 = 40f,               // y‑axis radius

            // Rotation of the ellipse’s x‑axis (the property we are interested in)
            Angle = 30f,            // 30 degrees tilt

            // Flags that control which of the four possible arcs is drawn
            LargeArcFlag = false,
            SweepFlag    = true,

            // End point of the arc (absolute coordinates)
            X = 200f,
            Y = 150f
        };

        // 4. Add the segment to the path’s segment list.
        path.PathSegList.AppendItem(arc);

        // 5. Optionally give the path a stroke so it is visible.
        path.SetAttribute("stroke", "steelblue");
        path.SetAttribute("fill", "none");

        // 6. Save the SVG file.
        doc.Save("ArcWithAngle.svg");
        Console.WriteLine("SVG saved – open ArcWithAngle.svg to see the tilted arc.");
    }
}
