using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // 1️⃣ Create path‑optimisation options and set the threshold.
        var pathOpts = new SVGPathOptimizationOptions
        {
            // Reduce the allowed error – only very accurate arc replacements will be made.
            ArcBuildingThreshold = 1.0f
        };

        // 2️⃣ Attach the path options to the document‑optimisation options.
        var docOpts = new SVGOptimizationOptions
        {
            PathOptimizationOptions = pathOpts
        };

        // 3️⃣ Load an SVG, run the optimisation and save the result.
        using (var svgDoc = new SvgDocument("input.svg"))
        {
            // The Optimize method accepts SVGOptimizationOptions.
            svgDoc.Optimize(docOpts);
            svgDoc.Save("output.svg");
        }
    }
}
