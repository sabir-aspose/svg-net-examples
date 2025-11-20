using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Define a filter that uses feDisplacementMap
        var filter = new SVGFilterElement(doc);
        filter.Id = "dispMap";

        // 3. Build the feDisplacementMap primitive
        var dispMap = new SVGFEDisplacementMapElementBuilder()
            .In("SourceGraphic")          // input image
            .In2("SourceAlpha")           // displacement map source
            .Scale(20)                    // strength of displacement
            .XChannelSelector(ChannelSelector.R) // use Red channel for X‑axis
            .YChannelSelector(ChannelSelector.G) // use Green channel for Y‑axis
            .Build();

        // 4. Add the primitive to the filter
        filter.AppendChild(dispMap);

        // 5. Add the filter to the document's <defs>
        var defs = new SVGDefsElement(doc);
        defs.AppendChild(filter);
        doc.RootElement.AppendChild(defs);

        // 6. Apply the filter to a rectangle (just to see the effect)
        var rect = new SVGRectElement(doc)
        {
            X = new SVGAnimatedLength(10),
            Y = new SVGAnimatedLength(10),
            Width = new SVGAnimatedLength(200),
            Height = new SVGAnimatedLength(100),
            Fill = new SVGPaint("url(#dispMap)")
        };
        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG
        doc.Save("DisplacementMap.svg");
    }
}
