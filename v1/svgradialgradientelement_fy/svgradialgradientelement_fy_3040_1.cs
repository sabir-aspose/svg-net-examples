using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Build a radial gradient with a custom focal point (fx, fy).
        var gradient = new SVGRadialGradientElementBuilder()
                           .Id("myGrad")
                           .Cx(50, LengthType.Px)   // centre x
                           .Cy(50, LengthType.Px)   // centre y
                           .Fx(30, LengthType.Px)   // focal point x
                           .Fy(70, LengthType.Px)   // focal point y (the property we are interested in)
                           .AddStop(0,   "red")
                           .AddStop(1,   "blue")
                           .Build();

        // 3. Append the gradient to the <defs> section of the document.
        doc.RootElement.AppendChild(gradient);

        // 4. Create a circle that uses the gradient as its fill.
        var circle = new SVGCircleElementBuilder()
                         .Cx(100).Cy(100).R(80)
                         .Fill("url(#myGrad)")
                         .Build();
        doc.RootElement.AppendChild(circle);

        // 5. Save the SVG (optional – just to see the result).
        doc.Save("radialGradient.svg");

        // 6. Read back the fy value from the created gradient.
        var radialGrad = (SVGRadialGradientElement)doc.GetElementById("myGrad");
        SVGAnimatedLength fy = radialGrad.Fy;
        Console.WriteLine($"fy = {fy.BaseVal.Value}{fy.BaseVal.UnitType}");
        // Output: fy = 70px
    }
}
