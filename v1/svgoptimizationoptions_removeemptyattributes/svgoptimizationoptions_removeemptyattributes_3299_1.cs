using System;
using Aspose.Svg;                     // Core SVG API
using Aspose.Svg.Toolkit.Optimizers; // Optimization options

class Program
{
    static void Main()
    {
        // 1. Create the options object with default settings
        var opt = new SVGOptimizationOptions();

        // 2. Change the flag – keep attributes that have empty values
        opt.RemoveEmptyAttributes = false;

        // 3. (Illustrative) Show the current setting
        Console.WriteLine($"RemoveEmptyAttributes = {opt.RemoveEmptyAttributes}");

        // 4. Pass the options to the optimizer when you run it.
        //    Example (the actual call depends on your workflow):
        //    SvgDocument doc = new SvgDocument("input.svg");
        //    doc.Optimize(opt);
        //    doc.Save("output.svg");
    }
}
