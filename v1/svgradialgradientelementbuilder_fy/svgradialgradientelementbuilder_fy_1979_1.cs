using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

// Create a new empty SVG document
using (var document = new SVGDocument())
{
    // -------------------------------------------------
    // 1️⃣ Build a <radialGradient> element
    // -------------------------------------------------
    var radialGrad = new SVGRadialGradientElementBuilder()
        // centre of the gradient (50 % , 50 %)
        .Cx(50, LengthType.Pct)
        .Cy(50, LengthType.Pct)

        // focal point – same x as centre, y shifted upward
        .Fx(50, LengthType.Pct)
        .Fy(30, LengthType.Pct)          // <-- sets the ‘fy’ attribute

        // radius of the gradient
        .R(40, LengthType.Pct)           // (R is also a builder method)
        // give the gradient an id so we can reference it later
        .Id("myRadialGrad")
        // finish building and obtain the concrete element
        .Build();

    // -------------------------------------------------
    // 2️⃣ Add the gradient to the <defs> section
    // -------------------------------------------------
    var defs = document.RootElement.GetOrCreateDefs();
    defs.AppendChild(radialGrad);

    // -------------------------------------------------
    // 3️⃣ Use the gradient to fill a simple circle
    // -------------------------------------------------
    var circle = new SVGCircleElement(document)
    {
        Cx = new SVGAnimatedLength(document, 100, LengthType.Px),
        Cy = new SVGAnimatedLength(document, 100, LengthType.Px),
        R  = new SVGAnimatedLength(document, 80, LengthType.Px)
    };
    circle.SetAttribute("fill", "url(#myRadialGrad)");
    document.RootElement.AppendChild(circle);

    // -------------------------------------------------
    // 4️⃣ Save the SVG
    // -------------------------------------------------
    document.Save("RadialGradient_Fy.svg");
}
