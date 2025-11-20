using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SvgDocument(@"input.svg");

        // 2. Create path‑optimisation options and enable the flag‑space removal
        var pathOpts = new SVGPathOptimizationOptions
        {
            RemoveSpaceAfterFlags = true   // <-- the option we are demonstrating
        };

        // 3. Attach the path options to the general optimisation options
        var opt = new SVGOptimizationOptions
        {
            PathOptimizationOptions = pathOpts
        };

        // 4. Run the optimiser – the document is rewritten in‑place
        doc.Optimize(opt);

        // 5. Save the optimized SVG
        doc.Save(@"output.svg");
    }
}
