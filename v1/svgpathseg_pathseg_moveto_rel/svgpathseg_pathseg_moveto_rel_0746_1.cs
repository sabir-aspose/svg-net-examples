using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <path> element and add it to the root
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Build a relative “moveto” segment (m)
        var moveRel = new SVGPathSegMovetoRel
        {
            X = 50,   // move 50 units to the right (relative)
            Y = 30    // move 30 units down (relative)
        };

        // 4. Append the segment to the path’s segment list
        path.PathSegList.AppendItem(moveRel);

        // 5. Verify the segment type – it must equal the constant
        Console.WriteLine($"Segment type: {moveRel.PathSegType} " +
                          $"(expected {SVGPathSeg.PATHSEG_MOVETO_REL})");

        // 6. Save the SVG file
        doc.Save("relative-moveto.svg");
    }
}
