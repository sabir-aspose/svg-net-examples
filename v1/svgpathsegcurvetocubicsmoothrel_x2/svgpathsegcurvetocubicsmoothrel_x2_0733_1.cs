using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // 2. Create a <path> element and add it to the document
        var path = new SVGPathElement(doc);
        root.AppendChild(path);

        // 3. Create a relative smooth‑cubic segment (s) with initial values
        //    x, y – end point; x2, y2 – second control point (relative)
        SVGPathSegCurvetoCubicSmoothRel seg =
            path.CreateSVGPathSegCurvetoCubicSmoothRel(
                x: 100,   // end‑point X offset
                y: 0,     // end‑point Y offset
                x2: 30,   // second control‑point X offset
                y2: -50); // second control‑point Y offset

        // 4. Adjust the second control‑point X coordinate after creation
        seg.X2 = 60;   // move the second control point further to the right

        // 5. Add the segment to the path’s segment list
        path.PathSegList.AppendItem(seg);

        // 6. Save the SVG to verify the result
        doc.Save("output.svg");
    }
}
