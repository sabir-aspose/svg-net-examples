using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any SVG that contains <path> elements with transforms)
        var doc = new SVGDocument("input.svg");

        // 2. Create path‑optimization options and enable transform application
        var pathOpts = new SVGPathOptimizationOptions
        {
            ApplyTransforms = true          // <-- apply the transform to the path data
        };

        // 3. Attach the path options to the document‑wide optimization options
        var docOpts = new SVGOptimizationOptions
        {
            PathOptimizationOptions = pathOpts
        };

        // 4. Run the optimizer (the Optimize method is part of the Aspose.SVG API)
        //    The optimizer will use the options we just configured.
        doc.Optimize(docOpts);

        // 5. Save the optimized SVG
        doc.Save("output.svg");
    }
}
