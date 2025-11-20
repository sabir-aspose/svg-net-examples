using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <path> element to the document.
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Create a relative lineto segment (l 30 40).
        SVGPathSegLinetoRel relSeg = path.CreateSVGPathSegLinetoRel(30f, 40f);

        // 4. Read the Y coordinate.
        Console.WriteLine($"Initial relative Y: {relSeg.Y}");

        // 5. Change the Y coordinate – move the end point 10 units higher.
        relSeg.Y = 30f;
        Console.WriteLine($"Modified relative Y: {relSeg.Y}");

        // 6. Append the segment to the path’s segment list.
        path.PathSegList.AppendItem(relSeg);

        // (Optional) Save the SVG to see the result.
        doc.Save("output.svg");
    }
}
