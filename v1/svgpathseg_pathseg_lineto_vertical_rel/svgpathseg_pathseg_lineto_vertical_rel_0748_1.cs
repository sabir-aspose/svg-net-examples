using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG that already contains a path.
        var doc = new SVGDocument("sample.svg");               // <-- your SVG file
        var path = (SVGPathElement)doc.RootElement.GetElementsByTagName("path")[0];

        // 2. Walk through the path’s segment list.
        foreach (SVGPathSeg seg in path.PathSegList)
        {
            // 3. Detect a relative vertical‑lineto segment.
            if (seg.PathSegType == SVGPathSeg.PATHSEG_LINETO_VERTICAL_REL)
            {
                // 4. Cast to the concrete type to access the Y property.
                var vSeg = (SVGPathSegLinetoVerticalRel)seg;
                Console.WriteLine($"Original relative Y = {vSeg.Y}");

                // 5. Change the relative Y offset (e.g., move 20 units down).
                vSeg.Y += 20;
                Console.WriteLine($"Modified relative Y = {vSeg.Y}");
            }
        }

        // 6. Save the modified SVG.
        doc.Save("sample_modified.svg");
    }
}
