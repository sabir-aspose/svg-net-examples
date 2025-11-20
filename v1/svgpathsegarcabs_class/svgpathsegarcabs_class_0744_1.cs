using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <path> element.
        var path = new SVGPathElement(doc);
        doc.RootElement.AppendChild(path);

        // 3. Build a segment list and add a line (M 10,10) for a start point.
        var segList = new SVGPathSegList();
        segList.Add(path.CreateSVGPathSegLinetoAbs(10f, 10f));   // move to (10,10)

        // 4. Create an absolute arc segment: A 40 40 0 1 1 100 100
        var arc = path.CreateSVGPathSegArcAbs(
            x: 100f,               // end‑point X
            y: 100f,               // end‑point Y
            r1: 40f,               // radius‑X
            r2: 40f,               // radius‑Y
            angle: 0f,             // rotation
            largeArcFlag: true,    // use the large arc
            sweepFlag: true);      // sweep clockwise

        // 5. (optional) modify properties after creation
        arc.Angle = 30f;          // rotate ellipse 30°
        arc.R1 = 50f;             // change radius‑X

        // 6. Add the arc to the segment list.
        segList.Add(arc);

        // 7. Assign the segment list to the path element.
        path.PathSegList = segList;

        // 8. Save the SVG.
        doc.Save("arc_example.svg");
    }
}
