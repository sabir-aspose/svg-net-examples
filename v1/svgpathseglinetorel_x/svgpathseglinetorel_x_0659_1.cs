using System;
using Aspose.Svg;                     // SVGDocument, SVGPathElement
using Aspose.Svg.Paths;               // SVGPathSegLinetoRel, SVGPathSegList

class Program
{
    static void Main()
    {
        // 1. Load an SVG that already contains a <path> element.
        var doc = new SVGDocument("input.svg");
        var path = (SVGPathElement)doc.RootElement.GetElementsByTagName("path")[0];

        // 2. Create a stand‑alone relative lineto segment (l 30 0).
        SVGPathSegLinetoRel seg = path.CreateSVGPathSegLinetoRel(30f, 0f);

        // 3. Read the current relative X value.
        Console.WriteLine($"Original X = {seg.X}");

        // 4. Change the relative X coordinate – move the line 50 units to the right.
        seg.X = 50f;
        Console.WriteLine($"Modified X = {seg.X}");

        // 5. Append the segment to the path’s segment list.
        //    (SVGPathSegList implements IEnumerable<SVGPathSeg> and has an Add method.)
        SVGPathSegList segList = path.PathSegList;
        segList.Add(seg);

        // 6. Save the modified SVG.
        doc.Save("output.svg");
    }
}
