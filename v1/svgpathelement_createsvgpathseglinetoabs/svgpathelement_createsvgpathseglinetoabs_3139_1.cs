using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a <path> element that will hold the segments.
        var path = new SVGPathElement(doc);
        doc.Root.AppendChild(path);

        // 3. Create an absolute line‑to segment (L 150 80).
        //    The method returns a parent‑less SVGPathSegLinetoAbs object.
        SVGPathSegLinetoAbs lineSeg = path.CreateSVGPathSegLinetoAbs(150f, 80f);

        // 4. (Optional) you can modify the coordinates after creation.
        // lineSeg.X = 150f;
        // lineSeg.Y = 80f;

        // 5. Build a segment list that contains the new segment.
        //    SVGPathSegList has a constructor that accepts IEnumerable<SVGPathSeg>.
        var segList = new SVGPathSegList(new[] { lineSeg });

        // 6. Assign the list to the path element.
        //    The PathSegList property is the standard way to set the “d” attribute.
        path.PathSegList = segList;

        // 7. Save the SVG file.
        doc.Save("lineto_abs_example.svg");
    }
}
