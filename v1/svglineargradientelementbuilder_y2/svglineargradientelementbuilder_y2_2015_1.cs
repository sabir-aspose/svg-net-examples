using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <defs> container – gradients are usually placed here
        var defs = doc.RootElement.AppendChild<SVGDefsElement>();

        // 3. Build a linear gradient and set its end‑point y‑coordinate with Y2
        var gradientBuilder = new SVGLinearGradientElementBuilder()
            .X1(0)                     // start x‑coordinate (default 0)
            .Y1(0)                     // start y‑coordinate (default 0)
            .X2(0)                     // end   x‑coordinate (vertical gradient)
            .Y2(150, LengthType.Px);   // end   y‑coordinate = 150 px

        // 4. Append the constructed <linearGradient> to <defs>
        defs.AppendChild(gradientBuilder.Build());

        // 5. Use the gradient to fill a rectangle
        var rect = doc.RootElement.AppendChild<SVGRectElement>();
        rect.Width  = new SVGAnimatedLength(200, LengthType.Px);
        rect.Height = new SVGAnimatedLength(200, LengthType.Px);
        rect.Fill   = new SVGAnimatedString("url(#linearGradient0)"); // first gradient gets this id

        // 6. Save the SVG file
        doc.Save("gradient_example.svg");
    }
}
