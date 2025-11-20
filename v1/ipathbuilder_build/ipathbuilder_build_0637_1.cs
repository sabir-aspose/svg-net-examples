using System;
using System.Collections.Generic;
using System.Drawing;               // PointF
using Aspose.Svg;                  // core SVG classes
using Aspose.Svg.ImageVectorization; // IPathBuilder

class Program
{
    static void Main()
    {
        // 1. Sample trace – a rough “V” shape
        var trace = new List<PointF>
        {
            new PointF(10, 10),
            new PointF(20, 30),
            new PointF(30, 10)
        };

        // 2. Obtain a concrete IPathBuilder implementation.
        //    PathBuilder (Aspose.Svg.Builder) implements IPathBuilder,
        //    so we can instantiate it directly.
        IPathBuilder builder = new PathBuilder();

        // 3. Build the optimized SVG path data string.
        string pathData = builder.Build(trace);

        // 4. Create an SVG document and add the path element.
        var doc = new SvgDocument();
        var path = doc.CreateElement<SvgPathElement>();
        path.D = pathData;               // set the “d” attribute
        path.Stroke = new SvgPaint("black");
        path.Fill = new SvgPaint("none");
        doc.Root.AppendChild(path);

        // 5. Save the result (optional – just to see the output)
        doc.Save("optimized_path.svg");
        Console.WriteLine($"Path data: {pathData}");
    }
}
