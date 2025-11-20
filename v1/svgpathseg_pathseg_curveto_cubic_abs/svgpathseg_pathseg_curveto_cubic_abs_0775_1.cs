using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a path with a cubic‑Bézier curve.
        //    (The file can be any SVG; here we create one on‑the‑fly.)
        var doc = new SVGDocument();
        var path = doc.CreateElement("path") as SVGPathElement;

        //   The "d" attribute uses the absolute cubic command C:
        //   M 10 10   C 20 30, 40 30, 50 10
        path.SetAttribute("d", "M10 10 C20 30 40 30 50 10");
        doc.RootElement.AppendChild(path);

        // 2. Iterate over the individual path segments.
        foreach (SVGPathSeg seg in path.PathSegList)
        {
            // 3. Check whether the segment is an absolute cubic Bézier.
            if (seg.PathSegType == SVGPathSeg.PATHSEG_CURVETO_CUBIC_ABS)
            {
                // 4. Cast to the concrete type to read its coordinates.
                //    (Both absolute and relative segment classes expose the same
                //     properties: X, Y, X1, Y1, X2, Y2.)
                var cubic = (SVGPathSegCurvetoCubicAbs)seg;

                Console.WriteLine("Found absolute cubic Bézier segment:");
                Console.WriteLine($"  End point      : ({cubic.X}, {cubic.Y})");
                Console.WriteLine($"  Control point1 : ({cubic.X1}, {cubic.Y1})");
                Console.WriteLine($"  Control point2 : ({cubic.X2}, {cubic.Y2})");
                Console.WriteLine($"  Command letter : {cubic.PathSegTypeAsLetter}");
            }
        }
    }
}
