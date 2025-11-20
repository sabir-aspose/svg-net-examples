using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;   // contains SVGOptimizationOptions

class Program
{
    static void Main()
    {
        // 1. Load the source SVG
        var doc = new SVGDocument("input.svg");

        // 2. Create optimisation options and explicitly set RemoveMetadata
        var opt = new SVGOptimizationOptions
        {
            // The default is true, but we set it explicitly for clarity
            RemoveMetadata = true
        };

        // 3. Optimise the document
        doc.Optimize(opt);          // Optimises the in‑memory document

        // 4. Save the optimised SVG
        doc.Save("output.svg");
        Console.WriteLine("SVG optimised – metadata removed.");
    }
}
