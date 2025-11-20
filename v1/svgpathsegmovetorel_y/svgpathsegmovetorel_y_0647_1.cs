using System;
using Aspose.Svg;               // core SVG classes
using Aspose.Svg.Paths;        // path‑segment classes

class Program
{
    static void Main()
    {
        // 1. Create a stand‑alone relative moveto segment (m 10,20)
        SVGPathSegMovetoRel moveto = new SVGPathElement()
                                      .CreateSVGPathSegMovetoRel(10f, 20f);

        // 2. Change only the relative Y coordinate (now m 10,30)
        moveto.Y = 30f;               // <-- SVGPathSegMovetoRel.Y in action

        // 3. Read back the coordinates
        float x = moveto.X;           // 10
        float y = moveto.Y;           // 30
        Console.WriteLine($"Relative moveto -> X: {x}, Y: {y}");

        // 4. Put the segment into a path‑segment list (optional, shows how it can be used)
        SVGPathSegList segList = new SVGPathSegList(new SVGPathSeg[] { moveto });

        // Further steps – e.g. assign segList to an SVGPathElement's PathData – are
        // possible but not required for demonstrating SVGPathSegMovetoRel.Y.
    }
}
