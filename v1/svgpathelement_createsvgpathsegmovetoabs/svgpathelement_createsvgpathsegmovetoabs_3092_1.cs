using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class CreateMovetoSegment
{
    static void Main()
    {
        // 1. Create a new, empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a <path> element that will hold the segment.
        var path = doc.CreateElement("path") as SVGPathElement;

        // 3. Use the factory method to obtain an absolute moveto segment (M 100 50).
        SVGPathSegMovetoAbs moveto = path.CreateSVGPathSegMovetoAbs(100f, 50f);

        // 4. (Optional) Change the coordinates after creation.
        moveto.X = 120f;   // new X coordinate
        moveto.Y = 80f;    // new Y coordinate

        // 5. Put the segment into a segment list.
        var segList = new SVGPathSegList();
        // The SVGPathSegList class has a constructor that accepts an IEnumerable<SVGPathSeg>.
        // We can initialise it with a single element array.
        segList = new SVGPathSegList(new[] { moveto });

        // 6. Assign the list to the path's Segments property.
        // (The property name is `Segments` in Aspose.SVG – it holds the SVGPathSegList.)
        path.Segments = segList;

        // 7. Add the path to the document root so it will be saved.
        doc.RootElement.AppendChild(path);

        // 8. Save the SVG file.
        doc.Save("moveto_example.svg");
        Console.WriteLine("SVG file created with an absolute moveto segment.");
    }
}
