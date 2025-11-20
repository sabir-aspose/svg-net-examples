using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a cubic‑bezier relative segment (command “c”)
        var cubicSeg = new SVGPathSegCurvetoCubicRel();

        // 2. Set the relative coordinates.
        //    X  – relative X of the end point
        //    Y  – relative Y of the end point (also required for a valid segment)
        //    X1, Y1 – first control point (relative)
        //    X2, Y2 – second control point (relative)
        cubicSeg.X  = 80f;   // move 80 units to the right from the current point
        cubicSeg.Y  = 0f;    // stay on the same Y level
        cubicSeg.X1 = 30f;   // first control point offset
        cubicSeg.Y1 = -40f;
        cubicSeg.X2 = 50f;   // second control point offset
        cubicSeg.Y2 = 40f;

        // 3. Put the segment into a path‑segment list.
        //    The list can later be assigned to an <path> element.
        SVGPathSegList segList = new SVGPathSegList(new SVGPathSeg[] { cubicSeg });

        // 4. (Optional) Create a simple SVG document and attach the list to a path.
        var doc = new SVGDocument();
        var path = doc.CreateElement("path") as SVGPathElement;
        path.PathSegList = segList;               // use the list we built
        path.SetAttribute("stroke", "black");
        path.SetAttribute("fill", "none");
        doc.RootElement.AppendChild(path);

        // 5. Save the SVG to verify the result.
        doc.Save("cubic-relative.svg");
        Console.WriteLine("SVG with relative cubic‑bezier saved.");
    }
}
