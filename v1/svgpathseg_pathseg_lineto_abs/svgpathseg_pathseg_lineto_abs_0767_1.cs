using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <path> element
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Create an absolute‑lineto segment (L 150,80)
        var lineSeg = new SVGPathSegLinetoAbs
        {
            X = 150f,   // absolute X coordinate of the end point
            Y = 80f     // absolute Y coordinate of the end point
        };

        // 4. Verify the segment type using the constant
        if (lineSeg.PathSegType == SVGPathSeg.PATHSEG_LINETO_ABS)
        {
            // 5. Append the segment to the path’s segment collection
            path.PathSegList.AppendItem(lineSeg);
        }

        // 6. Save the SVG (optional – just to see the result)
        doc.Save("absolute-line.svg");
    }
}
