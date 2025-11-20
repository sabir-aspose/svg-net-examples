using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // 1. Load the SVG you want to optimise
        var document = new SvgDocument("input.svg");

        // 2. Create optimisation options
        var options = new SVGOptimizationOptions();

        // 3. Enable/disable removal of unused <defs> content
        //    (true is the default, set to false to keep them)
        options.RemoveUnusedDefs = true;

        // 4. Run the optimiser – the Optimizer class accepts the options
        //    (the Optimizer API is part of Aspose.SVG; see the product docs for the exact call)
        var optimiser = new Optimizer();
        optimiser.Optimize(document, options);

        // 5. Save the optimised SVG
        document.Save("output.svg");
    }
}
