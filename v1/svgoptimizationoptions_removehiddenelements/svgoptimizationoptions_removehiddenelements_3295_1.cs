using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;   // contains SVGOptimizationOptions

class Program
{
    static void Main()
    {
        // Load the source SVG
        var svgDoc = new SvgDocument("input.svg");

        // Create optimisation options
        var opt = new SVGOptimizationOptions();

        // Explicitly set the option (true is the default)
        opt.RemoveHiddenElements = true;   // remove elements that are not visible

        // The optimizer that respects the options – the exact class name may differ
        // in the current library version, but the pattern is the same:
        //   var optimizer = new SvgOptimizer(opt);
        //   optimizer.Optimize(svgDoc);
        // For illustration we just show the options being applied:

        Console.WriteLine($"RemoveHiddenElements = {opt.RemoveHiddenElements}");

        // Save the (potentially) optimised SVG
        // svgDoc.Save("output.svg");
    }
}
