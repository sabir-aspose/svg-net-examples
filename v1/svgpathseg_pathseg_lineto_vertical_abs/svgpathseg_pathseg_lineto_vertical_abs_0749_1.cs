using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <path> element.
        var doc = new SVGDocument("sample.svg");

        // 2. Get the first <path> element (assume it exists).
        var pathElement = (SVGPathElement)doc.GetElementsByTagName("path")[0];

        // 3. Obtain the list of path‑segments.
        var segList = pathElement.PathSegList;

        // 4. Walk through the segments and look for absolute vertical lineto segments.
        for (int i = 0; i < segList.NumberOfItems; i++)
        {
            var seg = segList.GetItem(i);

            // The constant tells us the segment type.
            if (seg.PathSegType == SVGPathSeg.PATHSEG_LINETO_VERTICAL_ABS)
            {
                // Cast to the concrete type that exposes the Y property.
                var vSeg = (SVGPathSegLinetoVerticalAbs)seg;

                Console.WriteLine($"Original Y = {vSeg.Y}");

                // 5. Change the absolute Y coordinate (e.g., move it 20 units down).
                vSeg.Y += 20;

                Console.WriteLine($"Modified Y = {vSeg.Y}");
            }
        }

        // 6. Save the modified SVG.
        doc.Save("sample_modified.svg");
    }
}
