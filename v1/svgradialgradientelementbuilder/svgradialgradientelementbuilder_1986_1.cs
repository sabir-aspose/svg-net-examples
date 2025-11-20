using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a radial‑gradient element.
        var radialGradBuilder = new SVGRadialGradientElementBuilder()
                                   .Cx(50, LengthType.Px)   // centre X
                                   .Cy(50, LengthType.Px)   // centre Y
                                   .Fx(30, LengthType.Px)   // focal point X
                                   .Fy(30, LengthType.Px);  // focal point Y

        // 3. Obtain the concrete SVG element (the Build method is inherited from SVGElementBuilder<T>).
        SVGRadialGradientElement radialGrad = radialGradBuilder.Build();

        // 4. Give the gradient an id so it can be referenced.
        radialGrad.Id = "myRadialGrad";

        // 5. Add the gradient to the <defs> section of the document.
        doc.RootElement.Defs.Add(radialGrad);

        // 6. (Optional) Use the gradient – e.g., fill a circle.
        var circle = doc.RootElement.AddCircle(100, 100, 80);
        circle.SetAttribute("fill", "url(#myRadialGrad)");

        // 7. Save the SVG file.
        doc.Save("RadialGradientExample.svg");
    }
}
