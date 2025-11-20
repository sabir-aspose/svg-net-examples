using System;
using Aspose.Svg;                       // SVGDocument, etc.
using Aspose.Svg.Toolkit.Optimizers;    // SVGOptimizer, SVGOptimizationOptions

class Program
{
    static void Main()
    {
        // 1. Load an SVG file
        var doc = new SVGDocument("input.svg");

        // 2. Create custom optimization options (optional)
        var opts = new SVGOptimizationOptions
        {
            // round numeric list values to 3 decimals (default = true)
            CleanListOfValues = true,
            // collapse groups that only contain a single child (default = true)
            CollapseGroups = true,
            // enable path‑segment optimisation
            PathOptimizationOptions = new SVGPathOptimizationOptions()
        };

        // 3. Run the optimizer with the custom options
        SVGOptimizer.Optimize(doc, opts);

        // 4. Save the optimized SVG
        doc.Save("output.optimized.svg");
        Console.WriteLine("Optimization complete.");
    }
}
