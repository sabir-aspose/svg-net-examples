using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // 1. Load the SVG document you want to shrink.
        var doc = new SVGDocument("input.svg");

        // 2. Create an options object and tune a few settings.
        var opt = new SVGOptimizationOptions
        {
            // Round numeric list values to 3 decimals (default = true)
            CleanListOfValues = true,

            // Collapse groups that do not affect rendering (default = true)
            CollapseGroups = true,

            // Enable path‑level optimisation and tweak its behaviour.
            PathOptimizationOptions = new SVGPathOptimizationOptions
            {
                // Apply any transform attributes directly to the path data.
                ApplyTransforms = true,

                // Replace Bezier curves with arcs when the error is ≤ 2.0.
                ArcBuildingThreshold = 2.0
                // (ArcBuildingTolerance keeps its default value)
            }
        };

        // 3. Run the optimizer with the custom options.
        SVGOptimizer.Optimize(doc, opt);

        // 4. Save the optimized SVG.
        doc.Save("output.svg");
    }
}
