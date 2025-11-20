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
        var path = doc.CreateElement("path");

        // 3. Build a segment list that contains a cubic‑bezier segment
        var segList = new SVGPathSegList
        {
            // Move to (10,10) – absolute lineto (for a starting point)
            new SVGPathSegLinetoAbs { X = 10, Y = 10 },

            // Absolute cubic‑bezier: C 20,30 40,30 50,10
            new SVGPathSegCurvetoCubicAbs
            {
                X1 = 20,   // first control point
                Y1 = 30,
                X2 = 40,   // second control point
                Y2 = 30,
                X  = 50,   // end point
                Y  = 10
            }
        };

        // 4. Assign the segment list to the path's "d" attribute
        path.SetAttribute("d", segList.ToString());

        // 5. Add the path to the document and save
        doc.RootElement.AppendChild(path);
        doc.Save("cubic-bezier.svg");
    }
}
