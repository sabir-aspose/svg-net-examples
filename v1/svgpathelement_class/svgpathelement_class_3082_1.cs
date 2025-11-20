using System;
using Aspose.Svg;                 // core SVG API
using Aspose.Svg.Paths;           // path‑segment types

class Program
{
    static void Main()
    {
        // 1. Create a fresh <path> element (empty document for the demo)
        var doc   = new SVGDocument();               // creates an empty SVG document
        var path  = new SVGPathElement();             // the <path> element

        // 2. Build a new absolute line‑to segment (l 150,100)
        SVGPathSegLinetoAbs line = path.CreateSVGPathSegLinetoAbs(150f, 100f);

        // 3. The segment can be inspected – here we just print its coordinates
        Console.WriteLine($"Created segment: type={line.PathSegTypeAsLetter}, X={line.X}, Y={line.Y}");

        // 4. Attach the segment to the path’s segment list.
        //    The list is read‑only when animated, but we can replace it with a new list.
        var segList = new SVGPathSegList(new[] { line });
        path.PathSegList = segList;   // (PathSegList property exists on SVGPathElement)

        // 5. Add the path to the document and save (optional)
        doc.RootElement.AppendChild(path);
        doc.Save("output.svg");
    }
}
