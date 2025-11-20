using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;          // for StitchTiles enum

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <filter> element that will contain the turbulence primitive.
        var filterBuilder = new SVGFilterElementBuilder()
                                .Attribute("id", "turbFilter");   // give the filter an id

        // 3. Add <feTurbulence> to the filter and set the stitch‑tiles option.
        filterBuilder.AddFeTurbulence(
            type: SVG_TURBULENCE_TYPE_TURBULENCE,   // turbulence (not fractalNoise)
            baseFrequency: 0.05,
            numOctaves: 3,
            seed: 42,
            extend: b => b.StitchTiles(StitchTiles.Stitch)   // <-- the call we are demonstrating
        );

        // 4. Append the filter to the document’s <defs> section.
        doc.RootElement.AppendChild(filterBuilder.Build(doc));

        // 5. Use the filter on a simple rectangle so we can see the result.
        var rect = new SVGRectElementBuilder()
                        .Attribute("x", "0")
                        .Attribute("y", "0")
                        .Attribute("width", "200")
                        .Attribute("height", "200")
                        .Attribute("fill", "url(#turbFilter)")
                        .Build(doc);
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG.
        doc.Save("turbulence_stitch.svg");
    }
}
