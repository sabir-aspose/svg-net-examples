using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // 1. Create path‑optimization options
        var pathOpts = new SVGPathOptimizationOptions
        {
            ApplyTransforms = true,          // apply transforms to the path data
            ArcBuildingThreshold = 1.5      // tighter error bound for arc conversion
            // ArcBuildingTolerance can be set here as well if needed
        };

        // 2. Attach the path options to the document‑wide optimization options
        var docOpts = new SVGOptimizationOptions
        {
            PathOptimizationOptions = pathOpts,
            CleanListOfValues = true,        // example of another option
            CollapseGroups = true
        };

        // 3. Load an SVG file
        var svgDoc = new SVGDocument("input.svg");

        // 4. Optimize the document using the configured options
        svgDoc.Optimize(docOpts);

        // 5. Save the optimized SVG
        svgDoc.Save("output.svg");
    }
}
