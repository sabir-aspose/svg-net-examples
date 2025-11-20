using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Load the original SVG
        var doc = new SVGDocument("input.svg");

        // Build optimisation options
        var opt = new SVGOptimizationOptions
        {
            // Keep the default rounding of list values
            CleanListOfValues = true,

            // Merge redundant groups
            CollapseGroups = true,

            // Enable path‑segment optimisation with default settings
            PathOptimizationOptions = new SVGPathOptimizationOptions()
        };

        // Apply the optimisation
        SVGOptimizer.Optimize(doc, opt);

        // Save the reduced SVG
        doc.Save("output.svg");
    }
}
