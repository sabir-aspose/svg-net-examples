using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <path> element that will hold our commands.
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Create a relative arc segment:
        //    end point (x,y) = (30, 0)
        //    radii (r1,r2)   = (20, 20)
        //    rotation angle  = 0°
        //    largeArcFlag   = false
        //    sweepFlag      = true
        SVGPathSegArcRel arc = path.CreateSVGPathSegArcRel(
            x: 30f, y: 0f,
            r1: 20f, r2: 20f,
            angle: 0f,
            largeArcFlag: false,
            sweepFlag: true);

        // 4. Read the automatically‑filled X coordinate.
        Console.WriteLine($"Initial X = {arc.X}");

        // 5. Change the relative X coordinate – move the end point farther right.
        arc.X = 50f;               // now the arc ends 50 units to the right of the start point
        Console.WriteLine($"Modified X = {arc.X}");

        // 6. Add the arc segment to the path’s segment list.
        //    (SVGPathElement.PathSegList is the collection of commands.)
        path.PathSegList.AppendItem(arc);

        // 7. Save the SVG so you can see the result in a viewer.
        doc.Save("ArcRelExample.svg");
    }
}
