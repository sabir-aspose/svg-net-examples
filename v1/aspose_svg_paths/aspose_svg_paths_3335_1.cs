using System;
using Aspose.Svg;
using Aspose.Svg.Builder;   // PathBuilder
using Aspose.Svg.Paths;    // SVGPathSeg and related interfaces

class Program
{
    static void Main()
    {
        // 1️⃣ Build a path data string: M10 10 L30 10 V40 H10 Z
        var pb = new PathBuilder()
                     .M(10, 10)   // MoveTo (absolute)
                     .L(30, 10)   // LineTo (absolute)
                     .V(40)       // Vertical line (absolute)
                     .H(10)       // Horizontal line (absolute)
                     .Z();        // Close path

        string d = pb.Build();               // d = "M10 10 L30 10 V40 H10 Z"
        Console.WriteLine($"Path data: {d}");

        // 2️⃣ Load the path data into an SVG document (in‑memory)
        var doc = new SVGDocument();
        var path = (SVGPathElement)doc.CreateElement("path");
        path.SetAttribute("d", d);
        doc.RootElement.AppendChild(path);

        // 3️⃣ Iterate over the generated SVGPathSeg objects
        var segList = path.PathSegList;   // IList<SVGPathSeg>
        foreach (SVGPathSeg seg in segList)
        {
            Console.WriteLine(
                $"Segment: {seg.PathSegTypeAsLetter} (type={seg.PathSegType})");
        }
    }
}
