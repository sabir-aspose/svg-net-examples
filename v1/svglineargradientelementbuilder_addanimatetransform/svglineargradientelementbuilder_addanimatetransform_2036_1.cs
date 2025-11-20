using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Builder.Animation;   // for TransformationType

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <linearGradient> element.
        var gradientBuilder = new SVGLinearGradientElementBuilder()
            .AddStop(stop => stop
                .Offset("0%")
                .StopColor("red"))
            .AddStop(stop => stop
                .Offset("100%")
                .StopColor("blue"))
            // 3. Attach an <animateTransform> that rotates the gradient.
            .AddAnimateTransform(at => at
                .Type(TransformationType.Rotate)   // rotate animation
                .From("0")
                .To("360")
                .Dur("5s")
                .RepeatCount("indefinite"));

        // 4. Add the built gradient to the <defs> section of the SVG.
        var defs = doc.RootElement.AddDefs();
        defs.AppendChild(gradientBuilder.Build());

        // 5. Use the gradient on a rectangle so the animation is visible.
        doc.RootElement.AddRect(rect => rect
            .X("10")
            .Y("10")
            .Width("200")
            .Height("100")
            .Fill("url(#grad1)"));   // the gradient gets the id "grad1" inside Build()

        // 6. Save the SVG file.
        doc.Save("gradient-with-rotate.svg");
    }
}
