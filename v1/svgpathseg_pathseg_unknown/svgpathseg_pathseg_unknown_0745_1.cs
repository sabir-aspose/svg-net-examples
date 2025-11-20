using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Get the first <path> element (if any)
        var path = doc.GetElementsByTagName("path")[0] as SVGPathElement;
        if (path == null)
        {
            Console.WriteLine("No <path> element found.");
            return;
        }

        // 3. Iterate over the path‑segment list
        var segList = path.PathSegList;
        for (uint i = 0; i < segList.NumberOfItems; i++)
        {
            SVGPathSeg seg = segList.GetItem(i);

            // 4. Show the one‑character command (e.g., "M", "L", "C", …)
            Console.Write($"{seg.PathSegTypeAsLetter} ");

            // 5. Detect an unknown segment
            if (seg.PathSegType == SVGPathSeg.PATHSEG_UNKNOWN)
            {
                Console.WriteLine("(unknown segment type)");
            }
        }

        Console.WriteLine("\nDone.");
    }
}
