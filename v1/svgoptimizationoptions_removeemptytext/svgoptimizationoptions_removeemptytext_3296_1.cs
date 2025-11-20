using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // Load an SVG document that may contain empty <text> elements
        var svgDoc = new SvgDocument("input.svg");

        // Create optimisation options and explicitly set the flag
        var opt = new SVGOptimizationOptions
        {
            // This is the default, but we set it here for clarity
            RemoveEmptyText = true
        };

        // The optimizer consumes the options – the class name is SvgOptimizer
        // (the optimizer class is part of Aspose.SVG Toolkit)
        var optimizer = new SvgOptimizer(opt);
        optimizer.Optimize(svgDoc);

        // Save the cleaned SVG
        svgDoc.Save("output.svg");
    }
}
