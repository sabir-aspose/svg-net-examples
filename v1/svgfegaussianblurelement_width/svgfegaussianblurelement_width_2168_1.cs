using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <filter> with an <feGaussianBlur> primitive
        var doc = new SVGDocument("blur.svg");

        // Find the first <feGaussianBlur> element in the document
        var blurElement = doc.RootElement
                             .GetElementsByTagName("feGaussianBlur")[0] as SVGFEGaussianBlurElement;

        if (blurElement != null)
        {
            // The Width property is an SVGAnimatedLength (read‑only)
            SVGAnimatedLength width = blurElement.Width;

            // Output the raw value and its unit type
            Console.WriteLine($"Filter width: {width.BaseVal.Value} {width.BaseVal.UnitType}");
        }
        else
        {
            Console.WriteLine("No <feGaussianBlur> element found.");
        }
    }
}
