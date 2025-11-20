using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.Dom;             // DOM types (SVGSVGElement, etc.)

class Program
{
    static void Main()
    {
        // Load an SVG file (any valid SVG will do)
        var doc = new SvgDocument("input.svg");

        // The root element of an SVG document is always an SVGSVGElement
        var rootSvg = (SVGSVGElement)doc.RootElement;

        // 1️⃣ Read the current scale (default is 1.0)
        float originalScale = rootSvg.CurrentScale;
        Console.WriteLine($"Original scale: {originalScale}");

        // 2️⃣ Apply a new zoom factor – e.g., zoom to 150 %
        rootSvg.CurrentScale = 1.5f;

        // 3️⃣ Verify the change
        Console.WriteLine($"New scale set to: {rootSvg.CurrentScale}");

        // Save the modified SVG (the visual size will be zoomed when rendered)
        doc.Save("output.svg");
    }
}
