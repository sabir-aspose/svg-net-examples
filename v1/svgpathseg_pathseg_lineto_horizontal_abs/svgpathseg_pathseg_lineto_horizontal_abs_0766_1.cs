using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Add a <path> element whose data contains an absolute horizontal‑lineto (H).
        var path = (SVGPathElement)doc.CreateElementNS(SVGNamespace.SVG, "path");
        //   M10 20   – move to (10,20)
        //   H150     – draw a horizontal line to X = 150 (Y stays 20)
        //   V80      – (just to show other commands)
        path.SetAttribute("d", "M10 20 H150 V80");
        doc.RootElement.AppendChild(path);

        // 3. Get the list of path‑segment objects.
        SVGPathSegList segList = path.PathSegList;

        // 4. Walk through the segments and look for the absolute horizontal‑lineto.
        for (uint i = 0; i < segList.NumberOfItems; i++)
        {
            SVGPathSeg seg = segList.GetItem(i);

            // The constant tells us the segment type.
            if (seg.PathSegType == SVGPathSeg.PATHSEG_LINETO_HORIZONTAL_ABS)
            {
                Console.WriteLine($"Segment {i} is an absolute horizontal‑lineto (H).");
                // The concrete type for an H command is SVGPathSegLinetoHorizontalAbs,
                // which exposes the X coordinate.  The class is not listed in the
                // provided documentation, so here we only demonstrate detection.
            }
        }

        // 5. Save the SVG (optional – you can open the file to see the path).
        doc.Save("output.svg");
    }
}
