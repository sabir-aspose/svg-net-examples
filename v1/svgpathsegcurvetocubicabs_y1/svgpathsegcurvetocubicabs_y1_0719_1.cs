using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a <path> element.
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Build a path segment list.
        var segList = new SVGPathSegList();

        // Move to the start point (10,10)
        segList.AppendItem(new SVGPathSegMovetoAbs { X = 10, Y = 10 });

        // Absolute cubic Bézier curveto (C)
        var cubic = new SVGPathSegCurvetoCubicAbs
        {
            // First control point (30, 5) – Y1 is the Y coordinate of this point
            X1 = 30,
            Y1 = 5,          // <-- the property in question
            // Second control point (70, 5)
            X2 = 70,
            Y2 = 5,
            // End point of the curve (80, 10)
            X  = 80,
            Y  = 10
        };
        segList.AppendItem(cubic);

        // Close the path (optional)
        segList.AppendItem(new SVGPathSegClosePath());

        // 4. Assign the segment list to the path's "d" attribute.
        path.SetAttribute("d", segList.ToString());

        // 5. Save the SVG.
        doc.Save("cubic-bezier.svg");
    }
}
