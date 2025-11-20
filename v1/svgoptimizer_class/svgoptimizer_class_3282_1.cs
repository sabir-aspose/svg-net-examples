using System;
using Aspose.Svg;                     // core SVG API
using Aspose.Svg.Toolkit.Optimizers; // optimisation classes

class Program
{
    static void Main()
    {
        // 1. Load an SVG file into an SVGDocument
        var doc = new SVGDocument("input.svg");

        // 2. (Optional) create custom optimisation options
        var options = new SVGOptimizationOptions
        {
            // keep groups collapsed (default = true)
            CollapseGroups = true,
            // round list values to 3 decimals (default = true)
            CleanListOfValues = true,
            // no path‑optimisation in this simple demo
            PathOptimizationOptions = null
        };

        // 3. Optimise the document – you can use the overload with options
        SVGOptimizer.Optimize(doc, options);
        // or simply: SVGOptimizer.Optimize(doc); // default options

        // 4. Save the optimised SVG
        doc.Save("output.svg");
        Console.WriteLine("SVG optimisation completed.");
    }
}
