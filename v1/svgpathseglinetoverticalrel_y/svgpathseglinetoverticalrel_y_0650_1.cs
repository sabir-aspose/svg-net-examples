using System;
using Aspose.Svg;                     // Core namespace
using Aspose.Svg.Paths;               // Path‑segment classes

class Program
{
    static void Main()
    {
        // 1. Create a relative vertical‑line‑to segment that moves 30 units down.
        SVGPathSegLinetoVerticalRel vSeg = 
            new SVGPathElement().CreateSVGPathSegLinetoVerticalRel(30f);

        // 2. Inspect the initial Y value.
        Console.WriteLine($"Initial relative Y: {vSeg.Y}");

        // 3. Change the offset – make the line go only 10 units down.
        vSeg.Y = 10f;

        // 4. Verify the new value.
        Console.WriteLine($"Modified relative Y: {vSeg.Y}");

        // (Optional) You could now add the segment to an SVGPathElement's
        // path‑segment list, but the creation and use of the Y property
        // are demonstrated above.
    }
}
