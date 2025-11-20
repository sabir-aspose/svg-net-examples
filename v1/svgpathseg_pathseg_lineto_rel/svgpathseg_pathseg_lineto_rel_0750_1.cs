using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Create a <path> element.
        var path = (SVGPathElement)svgDoc.CreateElement("path");

        // 3. Build the path data:
        //    Move to (10,10) – absolute moveto (M)
        //    Draw a relative line (l) 30 units right and 20 units down.
        var segMove = new SVGPathSegMovetoAbs
        {
            X = 10,
            Y = 10
        };
        var segLineRel = new SVGPathSegLinetoRel
        {
            X = 30,   // relative X offset
            Y = 20    // relative Y offset
        };

        // 4. Add the segments to the path's segment list.
        path.PathSegList.AppendItem(segMove);
        path.PathSegList.AppendItem(segLineRel);

        // 5. (Optional) Verify the segment type using the constant.
        Console.WriteLine(segLineRel.PathSegType == SVGPathSeg.PATHSEG_LINETO_REL
            ? "Segment is a relative lineto"
            : "Unexpected segment type");

        // 6. Attach the path to the SVG root and save.
        svgDoc.RootElement.AppendChild(path);
        svgDoc.Save("relative_line.svg");
    }
}
