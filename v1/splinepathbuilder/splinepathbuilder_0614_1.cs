using System;
using System.Collections.Generic;
using System.Drawing;                     // PointF
using Aspose.Svg;
using Aspose.Svg.ImageVectorization;      // SplinePathBuilder

class Program
{
    static void Main()
    {
        // 1. Define the points that the curve must pass through
        var points = new List<PointF>
        {
            new PointF(10, 80),
            new PointF(40, 10),
            new PointF(80, 50),
            new PointF(120, 20),
            new PointF(160, 80)
        };

        // 2. Create a builder – optional tension (0‑1, 0.5 is a good default)
        var splineBuilder = new SplinePathBuilder(tension: 0.5f);

        // 3. Build the SVG path data string
        string pathData = splineBuilder.Build(points);

        // 4. Put the path into an SVG document (optional, just to show usage)
        var doc = new SvgDocument();
        var path = new Aspose.Svg.Dom.SvgPathElement(doc);
        path.SetAttribute("d", pathData);
        path.SetAttribute("stroke", "steelblue");
        path.SetAttribute("fill", "none");
        doc.RootElement.AppendChild(path);

        // 5. Save the result
        doc.Save("spline.svg");
        Console.WriteLine("SVG saved – path data: " + pathData);
    }
}
