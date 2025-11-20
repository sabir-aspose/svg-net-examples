using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class RadialGradientCxDemo
{
    static void Main()
    {
        // -------------------------------------------------
        // 1️⃣ Build a <radialGradient> and set its centre (cx)
        // -------------------------------------------------
        var gradientBuilder = new SVGRadialGradientElementBuilder()
                                  .Id("myGrad")                     // give it an id for later lookup
                                  .Cx(40, LengthType.Px)            // x‑coordinate of the centre = 40 px
                                  .Cy(60, LengthType.Px)            // y‑coordinate of the centre = 60 px
                                  .R(80, LengthType.Px)             // radius
                                  .AddStop(0,   "#ff0000")           // red at 0%
                                  .AddStop(100, "#0000ff");          // blue at 100%

        // The builder returns the concrete element that will be inserted into the SVG DOM
        SVGRadialGradientElement radialGrad = gradientBuilder.Build();

        // -------------------------------------------------
        // 2️⃣ Read the cx value back from the element
        // -------------------------------------------------
        // `Cx` is an SVGAnimatedLength – we are interested in its base (static) value.
        double cxValue = radialGrad.Cx.BaseVal.Value;   // → 40
        LengthType cxUnit = radialGrad.Cx.BaseVal.Unit; // → LengthType.Px

        Console.WriteLine($"The radial gradient centre X (cx) = {cxValue}{cxUnit}");

        // -------------------------------------------------
        // (Optional) Add the gradient to a document and save it
        // -------------------------------------------------
        var doc = new SVGDocument();
        doc.Root.AppendChild(radialGrad);               // attach the gradient to <svg>
        doc.Save("gradient.svg");
    }
}
