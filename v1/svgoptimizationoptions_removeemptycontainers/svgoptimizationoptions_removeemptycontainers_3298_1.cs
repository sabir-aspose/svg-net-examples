using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (replace with your own file path)
        var doc = new SvgDocument(@"C:\Input\sample.svg");

        // 2. Create optimisation options and change the flag if needed
        var opt = new SVGOptimizationOptions
        {
            // Set to false to keep empty <g>, <svg>, <defs>, … elements
            RemoveEmptyContainers = false
        };

        // 3. Run the optimiser – the overload that accepts SVGOptimizationOptions
        //    (the Optimize method is part of the Aspose.SVG toolkit)
        doc.Optimize(opt);

        // 4. Save the optimized SVG
        doc.Save(@"C:\Output\sample_optimized.svg");
    }
}
