using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file
        using (var document = new SVGDocument("input.svg"))
        {
            // 2. Locate the first <feTile> element in the DOM
            var feTile = document.GetElementsByTagName("feTile")[0] as SVGFETileElement;
            if (feTile == null)
            {
                Console.WriteLine("<feTile> element not found.");
                return;
            }

            // 3. Read the current X coordinate (static value)
            var currentX = feTile.X.BaseVal.Value;   // SVGAnimatedLength -> SVGLength -> double
            Console.WriteLine($"Current X: {currentX}");

            // 4. Change the X coordinate to 20 user‑space units
            feTile.X.BaseVal.Value = 20.0;

            // 5. Save the modified SVG
            document.Save("output.svg");
            Console.WriteLine("Modified SVG saved as output.svg");
        }
    }
}
