using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a filter that contains an feSpecularLighting element.
        //    Inside the filter we configure a spot‑light source and set its
        //    specularExponent to 30 (sharper highlight).
        var filter = new SVGFilterElementBuilder(doc)
            .AddFeSpecularLighting(
                // Action that configures the <feSpotLight> source
                spot => spot.SpecularExponent(30),

                // Required/optional parameters of <feSpecularLighting>
                specularConstant: 1.0,          // strength of the specular component
                specularExponent: 30,           // same value as the spot‑light (optional)
                surfaceScale: 1,                // depth of the surface
                input: "SourceGraphic",         // input image for the filter
                result: "spotResult")           // name of the filtered output
            .Build();                           // builds the <filter> element

        // 3. Put the filter into a <defs> section
        var defs = new SVGDefsElementBuilder(doc).Build();
        defs.AppendChild(filter);
        doc.RootElement.AppendChild(defs);

        // 4. Draw a rectangle and apply the filter
        var rect = new SVGRectElementBuilder(doc)
            .X(20).Y(20).Width(200).Height(120)
            .Fill("orange")
            .Filter($"url(#{filter.Id})")   // reference the filter by its generated id
            .Build();

        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG file
        doc.Save("spotlight.svg");
    }
}
