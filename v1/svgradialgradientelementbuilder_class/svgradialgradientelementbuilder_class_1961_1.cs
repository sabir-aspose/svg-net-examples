using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <defs> container – gradients are normally placed here
        var defs = (SVGDefsElement)doc.RootElement.AppendChild(doc.CreateElement("defs"));

        // 3. Build the radial gradient
        var radialBuilder = new SVGRadialGradientElementBuilder()
            .Cx(50, LengthType.Percent)   // centre X
            .Cy(50, LengthType.Percent)   // centre Y
            .Fx(30, LengthType.Percent)   // focal point X
            .Fy(30, LengthType.Percent);  // focal point Y

        // 4. Create the gradient element from the builder
        SVGRadialGradientElement radialGrad = radialBuilder.Build();   // inherited from SVGElementBuilder
        radialGrad.Id = "myRadialGrad";

        // 5. Add a simple <stop> child to define colours
        var stop1 = (SVGStopElement)radialGrad.AppendChild(doc.CreateElement("stop"));
        stop1.SetAttribute("offset", "0%");
        stop1.SetAttribute("stop-color", "red");

        var stop2 = (SVGStopElement)radialGrad.AppendChild(doc.CreateElement("stop"));
        stop2.SetAttribute("offset", "100%");
        stop2.SetAttribute("stop-color", "blue");

        // 6. Insert the gradient into <defs>
        defs.AppendChild(radialGrad);

        // 7. Use the gradient to fill a circle
        var circle = (SVGCircleElement)doc.RootElement.AppendChild(doc.CreateElement("circle"));
        circle.SetAttribute("cx", "120");
        circle.SetAttribute("cy", "120");
        circle.SetAttribute("r",  "100");
        circle.SetAttribute("fill", "url(#myRadialGrad)");

        // 8. Save the SVG file
        doc.Save("RadialGradientExample.svg");
    }
}
