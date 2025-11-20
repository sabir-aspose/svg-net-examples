using System;
using Aspose.Svg;
using Aspose.Svg.Toolkit.Optimizers;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any simple file will do)
        var doc = new SVGDocument("input.svg");

        // 2. Create the path‑optimization options
        var pathOptions = new SVGPathOptimizationOptions();

        // 3. Change the float‑precision from the default (3) to 1
        pathOptions.FloatPrecision = 1;

        // 4. Run the optimizer – the PathOptimizer uses the options we set
        var optimizer = new SVGPathOptimizer();
        optimizer.Options = pathOptions;
        optimizer.Optimize(doc);

        // 5. Save the optimized SVG
        doc.Save("output.svg");

        Console.WriteLine($"Optimization completed – FloatPrecision = {pathOptions.FloatPrecision}");
    }
}
