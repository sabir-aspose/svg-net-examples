using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // 1. Create the options object with default values.
        SVGOptimizationOptions opt = new SVGOptimizationOptions();

        // 2. Disable rounding of list numeric values.
        //    (If you want the default behaviour, simply omit this line.)
        opt.CleanListOfValues = false;

        // 3. Show the current setting – this is what you would pass to the optimizer.
        Console.WriteLine($"CleanListOfValues = {opt.CleanListOfValues}");

        // -----------------------------------------------------------------
        // The next step would be to call the optimizer, e.g.:
        //   SvgDocument doc = new SvgDocument("input.svg");
        //   doc.Optimize(opt);
        //   doc.Save("output.svg");
        // -----------------------------------------------------------------
        // The optimizer call is not shown because the exact method name
        // is not part of the supplied documentation.
    }
}
