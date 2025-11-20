using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <path> element to the document.
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Create an absolute vertical‑line segment (V) with an initial Y = 50.
        SVGPathSegLinetoVerticalAbs vSeg = path.CreateSVGPathSegLinetoVerticalAbs(50f);

        // 4. Read the Y coordinate.
        Console.WriteLine($"Initial Y = {vSeg.Y}");

        // 5. Change the Y coordinate to a new value (e.g., 120).
        vSeg.Y = 120f;
        Console.WriteLine($"Modified Y = {vSeg.Y}");

        // 6. Append the segment to the path’s segment list.
        //    (SVGPathElement exposes a PathSegList that holds SVGPathSeg objects.)
        path.PathSegList.AppendItem(vSeg);

        // 7. Save the SVG file – you will see a vertical line from (0,0) to (0,120).
        doc.Save("VerticalLine.svg");
    }
}
