using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document.
        var doc = new SvgDocument(@"input.svg");

        // 2. Create optimization options and enable description removal.
        var opt = new SVGOptimizationOptions
        {
            // The default is true, but we set it explicitly for clarity.
            RemoveDescriptions = true
        };

        // 3. Run the optimizer with the options.
        var optimizer = new SVGOptimizer();
        optimizer.Optimize(doc, opt);

        // 4. Save the optimized SVG.
        doc.Save(@"output.svg");
        Console.WriteLine("Optimization complete – descriptions removed.");
    }
}
