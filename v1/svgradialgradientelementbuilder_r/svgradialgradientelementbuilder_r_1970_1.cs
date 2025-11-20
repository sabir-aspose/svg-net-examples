using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Obtain a builder that works on the document.
        var svgBuilder = new SVGBuilder(doc);

        // 3. Add a radial gradient definition.
        //    - id = "myGrad"  (so we can reference it later)
        //    - centre at (50%, 50%)
        //    - radius = 40% of the bounding box (set with R)
        svgBuilder.AddRadialGradient(
            id: "myGrad",
            extend: g => g
                .Cx(50, LengthType.Percent)   // centre‑x
                .Cy(50, LengthType.Percent)   // centre‑y
                .R (40, LengthType.Percent)   // **radius**
        );

        // 4. Use the gradient as a fill for a circle.
        //    (The circle is placed at (150,150) with radius 100.)
        var circle = new SVGCircleElement(doc)
        {
            Cx   = new SVGAnimatedLength(150, LengthType.Px),
            Cy   = new SVGAnimatedLength(150, LengthType.Px),
            R    = new SVGAnimatedLength(100, LengthType.Px),
            Fill = new SVGPaintServer("url(#myGrad)")
        };
        doc.RootElement.AppendChild(circle);

        // 5. Save the SVG file.
        doc.Save("RadialGradientExample.svg");
    }
}
