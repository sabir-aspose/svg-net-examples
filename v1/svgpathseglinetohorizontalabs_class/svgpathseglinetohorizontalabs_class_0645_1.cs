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
        var path = new SVGPathElement(doc);
        doc.RootElement.AppendChild(path);

        // 3. Build a list of path segments.
        var segList = new SVGPathSegList();

        //   a) Move to the starting point (M 10,10)
        segList.Add(new SVGPathSegMovetoAbs { X = 10, Y = 10 });

        //   b) Absolute line‑to (L 100,50) – this is the class we have documentation for.
        var lineSeg = path.CreateSVGPathSegLinetoAbs(100, 50);
        segList.Add(lineSeg);

        // 4. Assign the segment list to the <path> element.
        path.PathSegList = segList;

        // 5. Save the SVG file.
        doc.Save("output.svg");
        Console.WriteLine("SVG created: output.svg");
    }
}
