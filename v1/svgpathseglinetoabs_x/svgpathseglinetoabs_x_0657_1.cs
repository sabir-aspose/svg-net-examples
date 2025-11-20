using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <path> element to the document.
        var path = doc.CreateElement("path") as SVGPathElement;
        doc.RootElement.AppendChild(path);

        // 3. Create an absolute lineto segment (L) at (100, 50).
        SVGPathSegLinetoAbs lineSeg = path.CreateSVGPathSegLinetoAbs(100f, 50f);

        // 4. Change the X coordinate – the line will now end at (150, 50).
        lineSeg.X = 150f;   // <-- SVGPathSegLinetoAbs.X in action

        // 5. Append the segment to the path’s segment list.
        path.PathSegList.AppendItem(lineSeg);

        // 6. Save the SVG file (optional – just to see the result).
        doc.Save("output.svg");
    }
}
