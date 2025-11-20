using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <defs> section – gradients are normally defined here
        var defs = doc.RootElement.AppendChild<SVGDefsElement>();

        // 3. Build a <radialGradient> element
        var radialGradient = new SVGRadialGradientElementBuilder()
                                 .Id("myGrad")               // give it an id for referencing
                                 .Cx(50, LengthType.Percent) // centre x
                                 .Cy(50, LengthType.Percent) // centre y
                                 .Fx(30, LengthType.Px)      // focal point x (the method we are demonstrating)
                                 .Fy(50, LengthType.Percent) // focal point y (optional, shown for completeness)
                                 .R(50, LengthType.Percent)  // radius
                                 .AddStop(0,   "#ff0000")    // red at 0%
                                 .AddStop(100, "#0000ff")    // blue at 100%
                                 .Build();                    // create the actual SVG element

        // 4. Append the gradient to <defs>
        defs.AppendChild(radialGradient);

        // 5. Create a shape that uses the gradient as its fill
        var circle = doc.RootElement.AppendChild<SVGCircleElement>();
        circle.Cx = new SVGAnimatedLength(150, LengthType.Px);
        circle.Cy = new SVGAnimatedLength(150, LengthType.Px);
        circle.R  = new SVGAnimatedLength(100, LengthType.Px);
        circle.SetAttribute("fill", "url(#myGrad)");

        // 6. Save the SVG file
        doc.Save("RadialGradientWithFx.svg");
    }
}
