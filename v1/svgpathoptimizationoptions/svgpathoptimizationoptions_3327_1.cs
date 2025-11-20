using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // 1. Load the SVG document you want to optimise.
        var doc = new SVGDocument("input.svg");

        // 2. Create path‑optimisation options.
        var pathOpts = new SVGPathOptimizationOptions
        {
            ApplyTransforms = true,          // apply transforms before optimisation
            ArcBuildingThreshold = 1.0      // tighter error bound for arc conversion
            // ArcBuildingTolerance can be set here as well, if needed
        };

        // 3. Attach the path options to the overall optimisation options.
        var opt = new SVGOptimizationOptions
        {
            PathOptimizationOptions = pathOpts,
            CleanListOfValues = true,        // other generic options (optional)
            CollapseGroups = true
        };

        // 4. Run the optimiser (the Optimize method is part of SVGDocument).
        doc.Optimize(opt);

        // 5. Save the optimised SVG.
        doc.Save("output.svg");
    }
}
