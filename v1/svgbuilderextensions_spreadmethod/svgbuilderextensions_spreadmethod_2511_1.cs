using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document.
        var doc = new SVGDocument();

        // Add the root <svg> element and configure its children.
        doc.Root.AddSvg(svg =>
        {
            // -------------------------------------------------
            // 1️⃣  Create a linear‑gradient definition.
            //    (The concrete builder type is provided by the
            //     Aspose.Svg.Builder API – it implements
            //     ISVGElementBuilder & IGradientStopElementBuilder.)
            // -------------------------------------------------
            var gradient = svg.AddLinearGradient("myGrad")
                              // 2️⃣  Set the spreadMethod attribute.
                              .SpreadMethod(SpreadMethod.Reflect);

            // (Optional) add stops – shown for completeness.
            gradient.AddStop(0.0, "#ff0000");   // red at 0%
            gradient.AddStop(1.0, "#0000ff");   // blue at 100%

            // -------------------------------------------------
            // 3️⃣  Use the gradient as a fill for a rectangle.
            // -------------------------------------------------
            svg.AddRect(10, 10, 200, 100)
               .Fill($"url(#{gradient.Id})");
        });

        // Save the SVG file.
        doc.Save("gradient_spreadmethod.svg");
    }
}
