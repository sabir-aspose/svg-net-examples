using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <path> element that will hold our segment list
        var path = doc.CreateElement("path") as SVGPathElement;

        // 3. Build a smooth cubic‑bezier relative segment:
        //    s 30 20 60 0   (relative X2=30, Y2=20, end point X=60, Y=0)
        SVGPathSegCurvetoCubicSmoothRel smoothSeg =
            path.CreateSVGPathSegCurvetoCubicSmoothRel(
                x: 60f,   // relative X of end point
                y: 0f,    // relative Y of end point
                x2: 30f,  // relative X of second control point
                y2: 20f   // relative Y of second control point
            );

        // (optional) change coordinates after creation
        smoothSeg.X  = 70f;   // new relative X of end point
        smoothSeg.Y  = -10f; // new relative Y of end point
        smoothSeg.X2 = 35f;  // new relative X of second control point

        // 4. Put the segment into a segment list
        var segList = new SVGPathSegList(new List<SVGPathSeg> { smoothSeg });

        // 5. Assign the list to the path's data attribute
        path.PathData = segList;

        // 6. Add the path to the document root and save
        doc.RootElement.AppendChild(path);
        doc.Save("smooth_cubic.svg");
    }
}
