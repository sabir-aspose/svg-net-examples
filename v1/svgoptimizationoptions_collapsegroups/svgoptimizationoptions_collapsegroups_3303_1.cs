using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Toolkit.Optimizers; // Optimization classes

class Program
{
    static void Main()
    {
        // 1. Load the source SVG
        var doc = new SvgDocument("input.svg");

        // 2. Create an optimization options object
        var opt = new SVGOptimizationOptions();

        // 3. Disable group collapsing (keep the original <g> hierarchy)
        opt.CollapseGroups = false;   // set to true to enable collapsing (default)

        // 4. Run the optimizer with the custom options
        doc.Optimize(opt);

        // 5. Save the optimized SVG
        doc.Save("output.svg");
        Console.WriteLine("Optimization completed.");
    }
}
