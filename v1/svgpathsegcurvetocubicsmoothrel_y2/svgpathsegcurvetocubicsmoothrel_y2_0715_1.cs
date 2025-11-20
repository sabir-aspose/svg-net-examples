using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <path> element that will hold our segments.
        var path = doc.CreateElement("path") as SVGPathElement;
        doc.RootElement.AppendChild(path);

        // 3. Create a relative smooth‑cubic‑curveto segment (s command).
        //    The constructor is public, so we can instantiate it directly.
        var smoothCubic = new SVGPathSegCurvetoCubicSmoothRel();

        // 4. Set the coordinates (all values are *relative* to the current point).
        smoothCubic.X  = 50;   // relative X of the end point
        smoothCubic.Y  = 0;    // relative Y of the end point
        smoothCubic.X2 = 30;   // relative X of the second control point
        smoothCubic.Y2 = 20;   // <-- the property we are interested in

        // 5. Append the segment to the path’s segment list.
        //    PathSegList is part of the SVGPathElement API.
        path.PathSegList.AppendItem(smoothCubic);

        // 6. Save the SVG so you can see the result.
        doc.Save("smooth_cubic.svg");
        Console.WriteLine("SVG saved – Y2 was set to " + smoothCubic.Y2);
    }
}
