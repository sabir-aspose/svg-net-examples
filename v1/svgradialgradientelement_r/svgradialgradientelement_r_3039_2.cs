using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Renderer.SkiaSharp;   // only needed if you want to render

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a radial gradient: centre (50,50), radius 40px, two colour stops
        var gradientBuilder = new SVGRadialGradientElementBuilder()
                                   .Cx(50)                     // centre X
                                   .Cy(50)                     // centre Y
                                   .R(40);                     // radius (the property we are interested in)

        // add colour stops (using the generic ElementBuilder API)
        gradientBuilder.AddStop(0.0, "red");
        gradientBuilder.AddStop(1.0, "blue");

        // 3. Append the gradient to <defs>
        var defs = doc.CreateElement("defs") as SVGDefsElement;
        doc.RootElement.AppendChild(defs);
        var radialGrad = gradientBuilder.Build();   // creates SVGRadialGradientElement
        defs.AppendChild(radialGrad);

        // 4. Create a circle that uses the gradient
        var circle = doc.CreateElement("circle") as SVGCircleElement;
        circle.Cx.BaseVal.Value = 60;
        circle.Cy.BaseVal.Value = 60;
        circle.R.BaseVal.Value  = 50;
        circle.SetAttribute("fill", $"url(#{radialGrad.Id})");
        doc.RootElement.AppendChild(circle);

        // 5. Read back the radius via the R property
        SVGAnimatedLength radiusAnim = radialGrad.R;          // <-- SVGRadialGradientElement.R
        double radius = radiusAnim.BaseVal.Value;            // actual numeric value
        Console.WriteLine($"Gradient radius = {radius}{radiusAnim.BaseVal.UnitType}");

        // (Optional) Save the SVG file
        doc.Save("radialGradient.svg");
    }
}
