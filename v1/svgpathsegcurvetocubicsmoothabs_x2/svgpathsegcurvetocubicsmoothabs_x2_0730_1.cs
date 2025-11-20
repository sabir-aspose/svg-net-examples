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

        // 3. Build the path segment list
        var segList = new SVGPathSegList();

        //   a) Move to the start point (M 10,10)
        var move = new SVGPathSegMovetoAbs { X = 10, Y = 10 };
        segList.Add(move);

        //   b) Add a smooth cubic Bézier segment (S)
        var smooth = new SVGPathSegCurvetoCubicSmoothAbs
        {
            // Second control point (X2, Y) – this is what X2 represents
            X2 = 80,          // absolute X of the second control point
            Y  = 40,          // absolute Y of the second control point

            // End point of the curve
            X  = 120,         // absolute X of the end point
            // Y of the end point is taken from the same property name (Y) – already set above
        };
        segList.Add(smooth);

        // 4. Assign the segment list to the path's "d" attribute
        path.SetAttribute("d", segList.ToString());

        // 5. Save the SVG (optional – just to see the result)
        doc.Save("smooth_cubic.svg");
    }
}
