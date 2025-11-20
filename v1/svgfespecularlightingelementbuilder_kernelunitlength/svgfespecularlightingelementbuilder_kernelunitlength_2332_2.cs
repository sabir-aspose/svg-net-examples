using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2️⃣ Build a filter with <feSpecularLighting>.
        var filterBuilder = new FilterElementBuilder()
            .AddFeSpecularLighting()
                // Set the kernel unit length (dx = 2, dy = 2)
                .KernelUnitLength(2, 2)
                // Optional: other specular‑lighting parameters
                .SpecularConstant(1.0)
                .SpecularExponent(20)
                .SurfaceScale(2.0)
            .Parent(); // returns to the FilterElementBuilder

        // 3️⃣ Append the filter to the SVG <defs> section.
        var filter = filterBuilder.Build();
        svgDoc.RootElement.AppendChild(filter);

        // 4️⃣ Create a circle and reference the filter.
        var circle = new SVGCircleElement(svgDoc)
        {
            Cx = new SVGAnimatedLength(150),
            Cy = new SVGAnimatedLength(150),
            R  = new SVGAnimatedLength(80),
            Fill = new SVGAnimatedPaint("orange")
        };
        // Apply the filter by its generated ID (e.g., "filter0").
        circle.SetAttribute("filter", $"url(#{filter.Id})");

        // 5️⃣ Add the circle to the document.
        svgDoc.RootElement.AppendChild(circle);

        // 6️⃣ Save the SVG.
        svgDoc.Save("SpecularLighting.svg");
    }
}
