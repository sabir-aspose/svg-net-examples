using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Paths;   // contains SVGPathSeg* classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Create a <path> element
        var path = (SvgPathElement)doc.CreateElement("path");

        // 3. Build a relative cubic‑bezier segment (c command)
        var cubic = new SVGPathSegCurvetoCubicRel
        {
            // control point 1 (relative to the previous point)
            X1 = 30f,
            Y1 = -10f,

            // control point 2 (relative to the previous point)
            X2 = 60f,
            Y2 = 20f,

            // end point of the segment – Y is set via the property in question
            X  = 90f,   // relative X coordinate
            Y  = 40f    // <-- SVGPathSegCurvetoCubicRel.Y
        };

        // 4. Add the segment to the path’s segment list
        path.PathSegList.Add(cubic);

        // 5. Append the path to the SVG root and save
        doc.RootElement.AppendChild(path);
        doc.Save("cubic_rel_example.svg");

        Console.WriteLine("SVG file created.");
    }
}
