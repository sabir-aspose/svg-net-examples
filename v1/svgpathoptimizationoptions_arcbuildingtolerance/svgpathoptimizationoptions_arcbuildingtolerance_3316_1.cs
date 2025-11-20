using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("input.svg");

        // 2. Create path‑optimization options and set the tolerance
        var pathOpts = new SVGPathOptimizationOptions
        {
            // Use a higher tolerance so more Bézier segments become arcs
            ArcBuildingTolerance = 0.8f   // 80 % of the radius
        };

        // 3. Attach the path options to the document‑wide optimization options
        var docOpts = new SVGOptimizationOptions
        {
            PathOptimizationOptions = pathOpts
        };

        // 4. Optimize the SVG document
        doc.Optimize(docOpts);

        // 5. Save the optimized SVG
        doc.Save("output.svg");
    }
}
