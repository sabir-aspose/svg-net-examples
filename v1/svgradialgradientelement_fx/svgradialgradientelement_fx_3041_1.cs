using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <defs> section – gradients are normally stored here
        var defs = (SVGDefsElement)doc.CreateElement("defs");
        doc.RootElement.AppendChild(defs);

        // 3. Build a radial gradient and set the focal‑point x‑coordinate (fx)
        SVGRadialGradientElement radialGrad = new SVGRadialGradientElementBuilder()
            .Id("myGrad")                                 // give the gradient an id
            .Cx(50, LengthType.Percent)                  // centre of the gradient (cx)
            .Cy(50, LengthType.Percent)                  // centre of the gradient (cy)
            .R (50, LengthType.Percent)                  // radius
            .Fx(30, LengthType.Percent)                  // **focal point x‑coordinate**
            .Fy(30, LengthType.Percent)                  // focal point y‑coordinate (optional)
            .Build();                                     // creates the SVGRadialGradientElement

        // 4. Add the gradient to <defs>
        defs.AppendChild(radialGrad);

        // 5. Read back the fx value via the Fx property
        SVGAnimatedLength fx = radialGrad.Fx;
        Console.WriteLine($"Gradient focal‑point X (fx) = {fx.BaseVal.Value}{fx.BaseVal.UnitType}");

        // 6. (Optional) Use the gradient – a simple circle filled with it
        var circle = (SVGCircleElement)doc.CreateElement("circle");
        circle.SetAttribute("cx", "150");
        circle.SetAttribute("cy", "150");
        circle.SetAttribute("r",  "100");
        circle.SetAttribute("fill", "url(#myGrad)");
        doc.RootElement.AppendChild(circle);

        // 7. Save the SVG (just to see the result)
        doc.Save("RadialGradientWithFx.svg");
    }
}
