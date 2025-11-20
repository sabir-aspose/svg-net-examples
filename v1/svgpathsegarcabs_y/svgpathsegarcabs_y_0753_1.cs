using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <path> element that will hold our arc segment
        var path = doc.CreateElement("path") as SVGPathElement;

        // 3. Create an absolute arc‑to segment (A command)
        //    Parameters: end‑point X, end‑point Y, radiusX, radiusY,
        //                rotation angle, large‑arc flag, sweep flag
        var arc = path.CreateSVGPathSegArcAbs(
            x: 150f,          // initial X of the end point
            y: 100f,          // initial Y of the end point (will be changed)
            r1: 50f,          // x‑axis radius
            r2: 50f,          // y‑axis radius
            angle: 0f,
            largeArcFlag: false,
            sweepFlag: true);

        // 4. **Use the Y property** – move the end point to a different Y coordinate
        arc.Y = 120f;   // <-- SVGPathSegArcAbs.Y in action

        // 5. Put the segment into a segment list and assign it to the path
        var segList = new SVGPathSegList(new SVGPathSeg[] { arc });
        path.PathSegList = segList;

        // 6. Append the path to the document and save the SVG file
        doc.RootElement.AppendChild(path);
        doc.Save("ArcExample.svg");
    }
}
