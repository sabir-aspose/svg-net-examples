using System;
using Aspose.Svg;                 // Core SVG classes
using Aspose.Svg.Paths;           // Path‑segment classes

class VerticalLinetoDemo
{
    static void Main()
    {
        // 1. Create a new SVG document and a <path> element.
        var doc  = new SVGDocument();
        var path = new SVGPathElement(doc);
        doc.Root.AppendChild(path);

        // 2. Create an absolute vertical‑lineto segment (V 120).
        SVGPathSegLinetoVerticalAbs vSeg = path.CreateSVGPathSegLinetoVerticalAbs(120f);

        // 3. Inspect the command letter and the Y coordinate.
        Console.WriteLine($"Command: {vSeg.PathSegTypeAsLetter}"); // prints "V"
        Console.WriteLine($"Initial Y: {vSeg.Y}");

        // 4. Change the Y coordinate – the segment now ends at Y = 200.
        vSeg.Y = 200f;
        Console.WriteLine($"Modified Y: {vSeg.Y}");

        // 5. Add the segment to the path’s segment list.
        path.PathSegList.AppendItem(vSeg);

        // 6. Save the SVG so you can view the result.
        doc.Save("VerticalLine.svg");
    }
}
