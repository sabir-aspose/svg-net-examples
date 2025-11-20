using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <path> element
        var path = (SVGPathElement)doc.CreateElement("path");

        // 3. Build the relative cubic‑Bezier segment (c command)
        var cubicSeg = new SVGPathSegCurvetoCubicRel
        {
            // start point is (0,0) by default – values are relative to it
            X1 = 30,   // first control point X offset
            Y  = 60,   // end point Y offset (Y1/Y2 are not listed, so we set only Y)
            X2 = 70,   // second control point X offset
            X  = 100   // end point X offset
        };

        // 4. Put the segment into a segment list
        var segList = new SVGPathSegList(new List<SVGPathSeg> { cubicSeg });

        // 5. Assign the list to the path's "d" attribute
        path.PathSegList = segList;

        // Optional: give the path a stroke so it is visible
        path.SetAttribute("stroke", "black");
        path.SetAttribute("fill", "none");

        // 6. Add the path to the SVG root and save
        doc.RootElement.AppendChild(path);
        doc.Save("cubic-relative.svg");
    }
}
