using System;
using Aspose.Svg;                 // Core SVG types
using Aspose.Svg.Paths;           // Path‑segment types

class Program
{
    static void Main()
    {
        // 1. Create an absolute lineto segment that ends at (150, 80)
        SVGPathSegLinetoAbs line = SVGPathElement.CreateSVGPathSegLinetoAbs(150f, 80f);

        // 2. Read the current Y coordinate
        Console.WriteLine($"Original Y = {line.Y}");

        // 3. Change the Y coordinate to 120 (move the end point down)
        line.Y = 120f;

        // 4. Verify the change
        Console.WriteLine($"Modified Y = {line.Y}");

        // (Optional) you could now add the segment to an SVGPathElement's
        // path‑segment list, but the creation and Y‑manipulation are the
        // core steps demonstrated here.
    }
}
