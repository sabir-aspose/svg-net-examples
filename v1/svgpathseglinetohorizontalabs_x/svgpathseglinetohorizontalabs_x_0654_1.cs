using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.PathSeg;   // contains SVGPathSeg* classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <path> element and add it to the document
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Build the path data:
        //    M 10 20   – move to (10,20)
        //    H 80      – absolute horizontal line to X = 80
        var segMove = path.CreateSVGPathSegMovetoAbs(10f, 20f);
        var segHAbs = path.CreateSVGPathSegLinetoHorizontalAbs(80f); // <-- the segment we are interested in

        // Add the segments to the path's segment list
        var segList = new SVGPathSegList(new SVGPathSeg[] { segMove, segHAbs });
        path.PathSegList = segList;

        // 4. Access the X coordinate of the horizontal‑lineto segment
        float endX = segHAbs.X;   // endX == 80
        Console.WriteLine($"Horizontal line ends at X = {endX}");

        // (Optional) Save the SVG to see the result
        doc.Save("horizontal_line.svg");
    }
}
