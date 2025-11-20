using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // builder helpers
using Aspose.Svg.Dom;              // SVG DOM classes

class GradientTransformDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a linear gradient to the <defs> section
        doc.RootElement.AddLinearGradient(g =>
        {
            // start‑point (x1,y1) and end‑point (x2,y2) of the gradient
            g.X1(0).Y1(0).X2(100).Y2(0);

            // two colour stops
            g.AddStop(0,   "#ff0000");   // red at 0%
            g.AddStop(100, "#0000ff");   // blue at 100%

            // 3. Apply a transform to the gradient – rotate 45°
            //    This uses the builder extension GradientTransform.
            g.GradientTransform(t => t.Rotate(45));
        });

        // 4. Use the gradient to fill a rectangle
        doc.RootElement.AddRectangle(r =>
        {
            r.X(10).Y(10).Width(200).Height(100);
            r.Fill("url(#linearGradient0)");   // the builder creates id "linearGradient0"
        });

        // 5. Save the SVG (or render, etc.)
        doc.Save("gradientTransform.svg");
    }
}
