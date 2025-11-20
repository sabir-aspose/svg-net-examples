using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Load the source SVG
        var doc = new SvgDocument("input.svg");

        // Create an options object and explicitly set the flag
        var opt = new SVGOptimizationOptions
        {
            // The property is true by default, but we set it here for clarity
            RemoveUnusedNamespaces = true
        };

        // Run the optimizer – the overload that accepts SVGOptimizationOptions
        // (the exact method name may differ; any optimizer that takes the options will respect the flag)
        doc.Optimize(opt);

        // Save the optimized SVG
        doc.Save("output.svg");
    }
}
