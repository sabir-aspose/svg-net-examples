using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Builder;            // FilterValueListBuilder

class Program
{
    static void Main()
    {
        // Load an existing SVG (or create a new one)
        var doc = new SvgDocument("input.svg");

        // Build a combined filter: 20 % blur + 150 % saturation + 30 % grayscale
        string filter = new FilterValueListBuilder()
                            .Blur(20)          // blur radius in pixels
                            .Saturate(1.5)     // 1.0 = 100 %
                            .Grayscale(0.3)    // 0.0‑1.0 range
                            .Build();          // → "blur(20px) saturate(1.5) grayscale(0.3)"

        // Apply the filter to the root <svg> element (or any child element)
        var root = doc.RootElement;
        root.SetAttribute("style", $"filter: {filter};");

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
