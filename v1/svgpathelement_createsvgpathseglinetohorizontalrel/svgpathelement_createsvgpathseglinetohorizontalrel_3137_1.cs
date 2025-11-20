using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty)
        var doc = new SVGDocument();

        // 2. Create a <path> element that will hold the segments
        var path = new SVGPathElement(doc);
        doc.RootElement.AppendChild(path);

        // 3. Build a segment list for the path
        var segList = new SVGPathSegList();

        // 4. Move to the start point (absolute M 10,20)
        var move = path.CreateSVGPathSegMovetoAbs(10f, 20f);
        segList.Add(move);

        // 5. Add a relative horizontal line‑to segment: h 30
        //    – this draws a line 30 units to the right of the current point
        var hSeg = path.CreateSVGPathSegLinetoHorizontalRel(30f);
        segList.Add(hSeg);

        // 6. Assign the segment list to the <path> element
        path.PathSegList = segList;   // PathSegList property is part of SVGPathElement

        // 7. Save the SVG file (optional)
        doc.Save("horizontal-line.svg");
        Console.WriteLine("SVG created with a relative horizontal line segment.");
    }
}
