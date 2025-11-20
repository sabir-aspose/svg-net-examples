using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a <path> element that will hold the segments.
        var path = new SVGPathElement(doc);
        doc.RootElement.AppendChild(path);

        // 3. Build a list of path segments.
        var segList = new SVGPathSegList();

        //   a) Move to the start point (M 10,20)
        var move = path.CreateSVGPathSegMovetoAbs(10f, 20f);
        segList.Add(move);

        //   b) Horizontal line to X = 150 (H 150)
        var horiz = path.CreateSVGPathSegLinetoHorizontalAbs(150f);
        segList.Add(horiz);

        //   c) Optional: line back to the start point (L 10,20)
        var lineBack = path.CreateSVGPathSegLinetoAbs(10f, 20f);
        segList.Add(lineBack);

        // 4. Assign the segment list to the <path> element.
        path.PathSegList = segList;   // PathSegList property is part of SVGPathElement

        // 5. Save the SVG to a file (or stream).
        doc.Save("horizontalLine.svg");
    }
}
