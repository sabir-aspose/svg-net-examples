using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty)
        var doc = new SVGDocument();

        // 2. Create a <path> element
        var path = (SVGPathElement)doc.CreateElement("path");

        // 3. Build an absolute arc segment:
        //    End point (150,100), radii (50,50), rotation 0°, large‑arc = false, sweep = true
        SVGPathSegArcAbs arc = path.CreateSVGPathSegArcAbs(
            x: 150f,
            y: 100f,
            r1: 50f,
            r2: 50f,
            angle: 0f,
            largeArcFlag: false,
            sweepFlag: true);

        // (optional) change a property – e.g., the sweep flag
        arc.SweepFlag = true;   // confirmed property in the docs

        // 4. Put the segment into a segment list
        var segList = new SVGPathSegList(new SVGPathSeg[] { arc });

        // 5. Assign the list to the path’s “d” attribute
        path.PathSegList = segList;   // PathSegList property exists on SVGPathElement

        // 6. Add the path to the document and save
        doc.RootElement.AppendChild(path);
        doc.Save("arc-example.svg");
    }
}
