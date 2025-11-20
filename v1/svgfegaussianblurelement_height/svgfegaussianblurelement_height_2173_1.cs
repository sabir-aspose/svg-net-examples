using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Filters;            // Filter‑related classes

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <feGaussianBlur> filter.
        var doc = new SVGDocument("input.svg");

        // 2. Find the first <feGaussianBlur> element in the document.
        var blurElement = doc.GetElementsByTagName("feGaussianBlur")[0]
                             as SVGFEGaussianBlurElement;

        if (blurElement == null)
        {
            Console.WriteLine("No <feGaussianBlur> element found.");
            return;
        }

        // 3. Read the Height property (SVGAnimatedLength).
        SVGAnimatedLength heightAnim = blurElement.Height;

        // 4. The animated length contains a base value (the static value).
        //    We can output its value and its unit type.
        Console.WriteLine($"Filter height: {heightAnim.BaseVal.Value} " +
                          $"{heightAnim.BaseVal.UnitType}");
    }
}
