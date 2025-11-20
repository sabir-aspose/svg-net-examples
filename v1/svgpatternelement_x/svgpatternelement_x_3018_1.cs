using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that already contains a <pattern> element (id="myPattern")
        using (var doc = new SVGDocument("sample.svg"))
        {
            // 2. Find the pattern element by its id
            var pattern = (SVGPatternElement)doc.GetElementById("myPattern");

            // 3. Read the current X position (base value of the animated length)
            var currentX = pattern.X.BaseVal.Value;   // SVGLength.Value → double
            Console.WriteLine($"Original pattern X = {currentX}");

            // 4. Change the X position – move the pattern 20 user‑space units to the right
            pattern.X.BaseVal.Value = currentX + 20;

            // 5. Save the modified SVG
            doc.Save("sample_modified.svg");
        }
    }
}
