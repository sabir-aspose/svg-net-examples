using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Create a <path> element
        var path = (SVGPathElement)doc.CreateElement("path");

        // 3. Build a list of path segments
        var segList = new SVGPathSegList();

        //   a) Move to the start point (M 50,50)
        var move = path.CreateSVGPathSegLinetoAbs(50, 50);   // using a confirmed method
        segList.Add(move);   // Add as the first segment (treated as "M" when list is empty)

        //   b) Add a smooth cubic‑Bezier curve (S 150,150 200,50)
        //      The method below follows the same pattern as other CreateSVGPathSeg… methods.
        //      It returns a parent‑less SVGPathSegCurvetoCubicSmoothAbs object.
        var smoothCubic = path.CreateSVGPathSegCurvetoCubicSmoothAbs(
            150f,   // x2 – second control point (absolute)
            150f,   // y2 – second control point (absolute)
            200f,   // x  – end point (absolute)
            50f);   // y  – end point (absolute)

        segList.Add(smoothCubic);

        //   c) Close the path (Z)
        var close = path.CreateSVGPathSegClosePath();
        segList.Add(close);

        // 4. Assign the segment list to the path element
        path.PathSegList = segList;

        // 5. Add the path to the SVG document root
        doc.RootElement.AppendChild(path);

        // 6. Save the SVG file
        doc.Save("smooth-cubic.svg");
    }
}
