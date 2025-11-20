using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <path> element to the document.
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Create an absolute arc‑to segment (A) – end point (100,100),
        //    initial radii (r1 = 30, r2 = 20), rotation 0°, large‑arc = false,
        //    sweep = true.
        SVGPathSegArcAbs arc = path.CreateSVGPathSegArcAbs(
            x: 100f, y: 100f,
            r1: 30f, r2: 20f,
            angle: 0f,
            largeArcFlag: false,
            sweepFlag: true);

        // 4. Read the current x‑axis radius.
        Console.WriteLine($"Original R1 (x‑axis radius): {arc.R1}");

        // 5. Change the x‑axis radius to make the arc wider.
        arc.R1 = 60f;               // <-- using the R1 property
        Console.WriteLine($"Modified R1 (x‑axis radius): {arc.R1}");

        // 6. Add the segment to the path’s segment list.
        path.PathSegList.AppendItem(arc);

        // 7. Save the SVG (optional – shows the result visually).
        doc.Save("arc_example.svg");
    }
}
