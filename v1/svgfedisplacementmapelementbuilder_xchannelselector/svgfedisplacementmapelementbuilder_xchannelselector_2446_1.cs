using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder classes
using Aspose.Svg.Filters;         // contains filter‑primitive interfaces

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document
        var doc = new SVGDocument();

        // 2. Create a filter definition
        var filter = new SVGFilterElement(doc);
        filter.Id = "dispMap";

        // 3. Build the <feDisplacementMap> primitive
        var dispMapBuilder = new SVGFEDisplacementMapElementBuilder()
                                 .In2("SourceGraphic")                 // second input
                                 .Scale(20)                            // displacement amount
                                 .XChannelSelector(ChannelSelector.R) // use Red channel for X
                                 .YChannelSelector(ChannelSelector.G); // use Green channel for Y

        // 4. Append the built primitive to the filter
        filter.AppendChild(dispMapBuilder.Build());

        // 5. Add the filter to the document’s <defs> section
        var defs = doc.GetElementsByTagName("defs")[0] as SVGDefsElement;
        if (defs == null)
        {
            defs = new SVGDefsElement(doc);
            doc.RootElement.AppendChild(defs);
        }
        defs.AppendChild(filter);

        // 6. Apply the filter to a rectangle (just to show usage)
        var rect = new SVGRectElement(doc)
        {
            X = 10, Y = 10, Width = 200, Height = 100,
            Fill = new SVGPaint("red"),
            Filter = new SVGAnimatedString("url(#dispMap)")
        };
        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG (or render it)
        doc.Save("DisplacementMap.svg");
    }
}
