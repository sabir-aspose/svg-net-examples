using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // 1. Load the SVG you want to optimise
        var document = new SVGDocument("input.svg");

        // 2. Create an options object and change the flag if needed
        var opt = new SVGOptimizationOptions();
        // Example: keep the original line breaks and indentation
        opt.RemoveIndentsAndLineBreaks = false;

        // 3. Run the optimiser (the optimiser class uses the options object)
        var optimiser = new SvgOptimizer(opt);
        optimiser.Optimise(document);

        // 4. Save the (now possibly minified) SVG
        document.Save("output.svg");
    }
}
