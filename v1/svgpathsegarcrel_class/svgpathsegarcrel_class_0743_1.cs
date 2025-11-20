using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a path element (the container for path segments)
        SVGPathElement path = new SVGPathElement();

        // 2. Build a relative arc‑to segment:
        //    end point = (relativeX, relativeY) = (80, 0)
        //    radii = (40, 40), rotation = 0°, large‑arc = false, sweep = true
        SVGPathSegArcRel arc = path.CreateSVGPathSegArcRel(
            x: 80f,
            y: 0f,
            r1: 40f,
            r2: 40f,
            angle: 0f,
            largeArcFlag: false,
            sweepFlag: true);

        // 3. (Optional) modify any property after creation
        arc.Angle = 30f;          // rotate ellipse 30°
        arc.LargeArcFlag = true; // request the large‑arc variant
        arc.SweepFlag = false;   // counter‑clockwise sweep

        // 4. Add the segment to the path’s segment list
        //    (SVGPathSegList implements IEnumerable<SVGPathSeg>)
        path.PathSegList.Add(arc);

        // 5. Save the SVG (the document creation is omitted for brevity)
        // new SVGDocument().AddChild(path).Save("arc.svg");
    }
}
