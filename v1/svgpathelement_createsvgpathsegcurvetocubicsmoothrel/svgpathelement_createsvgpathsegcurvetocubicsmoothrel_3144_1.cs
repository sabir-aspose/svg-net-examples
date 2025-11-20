using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty root <svg> element)
        var doc = new SVGDocument();

        // 2. Create a <path> element that will hold the path data
        var path = (SVGPathElement)doc.CreateElement("path");

        // 3. Build a relative smooth‑cubic‑bezier segment:
        //    s 30 10  60 0   (relative to the current point)
        //    x2 = 30, y2 = 10   – second control point
        //    x  = 60, y  = 0    – end point
        SVGPathSegCurvetoCubicSmoothRel smoothCubic =
            path.CreateSVGPathSegCurvetoCubicSmoothRel(
                x: 60f,   // relative end‑point X
                y: 0f,    // relative end‑point Y
                x2: 30f,  // relative second control‑point X
                y2: 10f   // relative second control‑point Y
            );

        // 4. Create a path‑segment list and add the segment to it
        var segList = new SVGPathSegList();
        segList.Add(smoothCubic);

        // 5. Assign the list to the <path> element
        path.PathSegList = segList;          // property exists on SVGPathElement
        path.SetAttribute("stroke", "black");
        path.SetAttribute("fill", "none");

        // 6. Append the <path> to the document and save
        doc.RootElement.AppendChild(path);
        doc.Save("smooth-cubic.svg");
        Console.WriteLine("SVG file created.");
    }
}
