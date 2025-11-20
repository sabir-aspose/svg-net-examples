using System;
using Aspose.Svg;
using Aspose.Svg.PathSeg;          // contains SVGPathSeg* classes
using Aspose.Svg.Dom;             // contains SVGDocument, SVGPathElement, etc.

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <path> element that will hold our segments.
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.Root.AppendChild(path);

        // 3. Create a relative arc segment (a) using the factory method.
        //    Parameters: end‑point offset (x,y), radii (r1,r2), rotation angle,
        //    large‑arc flag, sweep flag.
        SVGPathSegArcRel arc = path.CreateSVGPathSegArcRel(
            x: 80f,          // relative X offset of the end point
            y: 0f,           // relative Y offset of the end point
            r1: 40f,         // **initial x‑axis radius**
            r2: 20f,         // y‑axis radius
            angle: 0f,       // ellipse rotation
            largeArcFlag: false,
            sweepFlag: true);

        // 4. Read the current radius.
        Console.WriteLine($"Original R1 (x‑radius): {arc.R1}");

        // 5. Change the x‑axis radius.
        arc.R1 = 60f;                     // make the ellipse wider
        Console.WriteLine($"Modified R1 (x‑radius): {arc.R1}");

        // 6. Add the segment to the path’s segment list.
        //    SVGPathSegList has a constructor that accepts an IEnumerable<SVGPathSeg>.
        var segList = new SVGPathSegList(new[] { arc });
        path.PathSegList = segList;       // assign the list to the <path> element

        // 7. Save the SVG (optional – shows the result in a file).
        doc.Save("arc_example.svg");
    }
}
