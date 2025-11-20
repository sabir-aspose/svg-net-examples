using System;
using Aspose.Svg.Toolkit.Optimizers;   // SVGOptimizationOptions lives here

class Program
{
    static void Main()
    {
        // Create the options object – all flags are true by default
        var opt = new SVGOptimizationOptions();

        // Show the default value
        Console.WriteLine($"Default RemoveUselessStrokeAndFill = {opt.RemoveUselessStrokeAndFill}");

        // If you do NOT want the optimizer to delete unused stroke/fill attributes:
        opt.RemoveUselessStrokeAndFill = false;

        // Verify the change
        Console.WriteLine($"After change RemoveUselessStrokeAndFill = {opt.RemoveUselessStrokeAndFill}");

        // The `opt` instance can now be supplied to the SVG optimizer
        // (e.g., new SvgOptimizer(opt).Optimize(...));
    }
}
