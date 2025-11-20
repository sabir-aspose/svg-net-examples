using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <filter> element that contains an <feSpecularLighting> primitive.
        var filterBuilder = new SVGFilterElementBuilder(doc)
            .Id("specularFilter");                     // give the filter an id

        // 3. Configure the feSpecularLighting primitive.
        var specularBuilder = new SVGFESpecularLightingElementBuilder()
            .SpecularConstant(1.2)      // intensity of specular reflection (≥ 0)
            .SpecularExponent(30)      // focus of the highlight (1‑128)
            .SurfaceScale(2.0);         // height of the surface for lighting

        // 4. Add the primitive to the filter.
        filterBuilder.AddChild(specularBuilder);

        // 5. Append the filter to the document’s <defs> section.
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 6. Apply the filter to a simple rectangle (just to show usage).
        var rect = new SVGRectElementBuilder(doc)
            .X(10).Y(10).Width(180).Height(100)
            .Fill("orange")
            .Filter("url(#specularFilter)")
            .Build();

        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG.
        doc.Save("SpecularLighting.svg");
    }
}
