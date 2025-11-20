using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a linearGradient element
        var gradBuilder = new SVGLinearGradientElementBuilder()
            .Id("myGrad")                     // give the gradient an id
            .X1(0)                             // start point (x = 0)
            .Y1(0)                             // start point (y = 0)  <-- Y1 usage
            .X2(0)                             // end point   (x = 0)
            .Y2(100, LengthType.Px);          // end point   (y = 100)

        // 3. Add two colour stops (using the generic element builder)
        gradBuilder.AddStop(0, "red");   // 0 % → red
        gradBuilder.AddStop(1, "blue");  // 100 % → blue

        // 4. Insert the gradient into <defs>
        var defs = doc.RootElement.AppendChild<SVGDefsElement>();
        defs.AppendChild(gradBuilder.Build());

        // 5. Create a rectangle that uses the gradient as fill
        var rect = doc.RootElement.AppendChild<SVGRectElement>();
        rect.X = new SVGLength(10);
        rect.Y = new SVGLength(10);
        rect.Width = new SVGLength(200);
        rect.Height = new SVGLength(200);
        rect.Fill = new SVGPaint("url(#myGrad)");

        // 6. Save the SVG
        doc.Save("gradient_example.svg");
    }
}
