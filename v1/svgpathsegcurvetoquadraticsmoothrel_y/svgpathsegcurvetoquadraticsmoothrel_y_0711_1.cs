using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <path> element that will hold our segments
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Create a relative smooth‑quadratic‑curve segment
        var quadSmooth = new SVGPathSegCurvetoQuadraticSmoothRel();

        //   • Set the relative X coordinate (optional, shown for completeness)
        quadSmooth.X = 40f;   // move 40 units to the right

        //   • Set the relative Y coordinate – this is the property you asked about
        quadSmooth.Y = 25f;   // move 25 units down from the current point

        // 4. Append the segment to the path’s segment list
        path.PathSegList.AppendItem(quadSmooth);

        // 5. Save the SVG so you can see the result
        doc.Save("quadratic-smooth.svg");
    }
}
