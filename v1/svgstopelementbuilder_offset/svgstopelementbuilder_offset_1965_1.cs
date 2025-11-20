using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a linear gradient definition
        var gradientBuilder = new SVGLinearGradientElementBuilder()
            .Id("myGrad")
            .X1(0).Y1(0)          // start point
            .X2(1).Y2(0);         // end point

        // 3. First colour‑stop at 0 % (red)
        var stop1 = new SVGStopElementBuilder()
            .Offset(0, StopUnitType.Percentage)          // offset = 0%
            .AddStyle("stop-color", "#ff0000");          // red

        // 4. Second colour‑stop at 100 % (blue)
        var stop2 = new SVGStopElementBuilder()
            .Offset(100, StopUnitType.Percentage)        // offset = 100%
            .AddStyle("stop-color", "#0000ff");          // blue

        // 5. Attach the stops to the gradient
        gradientBuilder
            .AppendChild(stop1)
            .AppendChild(stop2);

        // 6. Add the gradient to the <defs> section of the document
        var defs = doc.RootElement.AppendChild<SVGDefsElementBuilder>();
        defs.AppendChild(gradientBuilder);

        // 7. Use the gradient to fill a rectangle
        var rect = new SVGRectElementBuilder()
            .X(10).Y(10).Width(200).Height(100)
            .Fill("url(#myGrad)");
        doc.RootElement.AppendChild(rect);

        // 8. Save the SVG
        doc.Save("gradient.svg");
        Console.WriteLine("SVG file created.");
    }
}
