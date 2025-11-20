using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <filter> with an <feGaussianBlur> element.
        // (Replace "sample.svg" with the path to your file.)
        using (var document = new SVGDocument("sample.svg"))
        {
            // Find the Gaussian‑blur filter primitive by its id.
            // Assume the <feGaussianBlur> element has id="blur".
            var blur = (SVGFEGaussianBlurElement)document.GetElementById("blur");

            // Access the Y property – it is an SVGAnimatedLength.
            SVGAnimatedLength yLength = blur.Y;

            // The actual numeric value is stored in BaseVal.Value (float).
            float yValue = yLength.BaseVal.Value;

            Console.WriteLine($"The <feGaussianBlur> element's y attribute = {yValue}");
        }
    }
}
