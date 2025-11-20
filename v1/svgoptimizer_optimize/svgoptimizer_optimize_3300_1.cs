using System;
using Aspose.Svg;                         // SVGDocument, SvgFileSource
using Aspose.Svg.Toolkit.Optimizers;      // SVGOptimizer, SVGOptimizationOptions, SVGPathOptimizationOptions;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (or any stream) into an SVGDocument.
        var doc = new SVGDocument(new SvgFileSource("input.svg"));

        // 2. Create custom optimisation options (optional).
        var options = new SVGOptimizationOptions
        {
            CleanListOfValues = true,          // round list values to 3 decimals (default = true)
            CollapseGroups   = true,           // merge empty/excess groups (default = true)
            PathOptimizationOptions = new SVGPathOptimizationOptions
            {
                ApplyTransforms = true,        // apply transforms to path segments
                ArcBuildingThreshold = 2.0     // tighter tolerance for arc conversion
            }
        };

        // 3. Optimise the document – you can call the overload with or without options.
        SVGOptimizer.Optimize(doc, options);   // or SVGOptimizer.Optimize(doc);

        // 4. Save the optimised SVG.
        doc.Save("output.svg");
    }
}
