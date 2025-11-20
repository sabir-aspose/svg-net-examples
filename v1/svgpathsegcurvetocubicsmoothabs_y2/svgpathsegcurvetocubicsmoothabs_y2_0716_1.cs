using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <path> element to the document
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Build a smooth‑cubic segment (absolute "S")
        //    – end point (X,Y) = (150, 100)
        //    – second control point (X2,Y2) = (120, 30)
        var smoothSeg = new SVGPathSegCurvetoCubicSmoothAbs
        {
            X  = 150f,          // end point X
            Y  = 100f,          // end point Y
            X2 = 120f,          // second control point X
            Y2 = 30f            // **second control point Y**  <-- the property you asked about
        };

        // 4. Create a segment list and assign it to the path
        var segList = new SVGPathSegList(new SVGPathSeg[] { smoothSeg });
        path.PathSegList = segList;

        // 5. Save the SVG
        doc.Save("smooth_cubic.svg");
        Console.WriteLine("SVG saved – check smooth_cubic.svg");
    }
}
