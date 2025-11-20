using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <path> element
        var path = (SVGPathElement)doc.CreateElement("path");

        // 3. Build a path‑segment list
        var segList = new SVGPathSegList();

        // 4. Add a smooth cubic absolute segment (S command)
        var smoothSeg = new SVGPathSegCurvetoCubicSmoothAbs
        {
            // Set the end‑point of the segment
            X = 150f,          // ← absolute X coordinate (what X does)
            Y = 80f,           // absolute Y coordinate (required)
            // Set the second control point (the first is inferred)
            X2 = 120f          // absolute X coordinate of the second control point
        };
        segList.Add(smoothSeg);

        // 5. Assign the segment list to the path's "d" attribute
        path.PathSegList = segList;

        // 6. Add the path to the SVG root
        doc.RootElement.AppendChild(path);

        // 7. Save the SVG file
        doc.Save("smooth-cubic.svg");
        Console.WriteLine("SVG file created.");
    }
}
