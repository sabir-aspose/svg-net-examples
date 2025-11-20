using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("input.svg");

        // Create optimisation options
        var opt = new SVGOptimizationOptions
        {
            // Enable path‑segment optimisation
            PathOptimizationOptions = new SVGPathOptimizationOptions
            {
                ApplyTransforms = true,          // bake transforms into the path data
                ArcBuildingThreshold = 1.0,     // tighter error bound for arc conversion
                // ArcBuildingTolerance keeps its default (2.5)
            },

            // Other options can stay at their defaults
            CollapseGroups = true,
            CleanListOfValues = true
        };

        // Run the optimiser with the custom options
        SVGOptimizer.Optimize(doc, opt);

        // Save the optimized SVG
        doc.Save("output.svg");
    }
}
