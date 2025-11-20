using System;
using Aspose.Svg;                 // SVG document classes
using Aspose.Svg.Paths;           // SVGPathSeg* classes

class Program
{
    static void Main()
    {
        // 1. Create a stand‑alone absolute lineto segment (L 150 80)
        SVGPathSegLinetoAbs lineSeg = new SVGPathElement()
                                         .CreateSVGPathSegLinetoAbs(150f, 80f);

        // 2. Inspect its properties
        Console.WriteLine($"Type: {lineSeg.PathSegTypeAsLetter}"); // L
        Console.WriteLine($"X = {lineSeg.X}, Y = {lineSeg.Y}");

        // 3. (Optional) modify the coordinates
        lineSeg.X = 200f;
        lineSeg.Y = 120f;
        Console.WriteLine($"Modified to X = {lineSeg.X}, Y = {lineSeg.Y}");

        // 4. Clean up
        lineSeg.Dispose();
    }
}
