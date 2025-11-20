using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class DisplacementMapDemo
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Build a filter that contains an feDisplacementMap primitive
        var filter = new FilterBuilder()
            .Id("dispMap")
            // the primitive itself
            .AddFeDisplacementMap()
                // use the red channel for X‑displacement
                .XChannelSelector(ChannelSelector.R)          // <-- enum version
                // alternatively you could set the raw constant:
                // .XChannelSelector((ChannelSelector)SVGFEDisplacementMapElement.SVG_CHANNEL_R)
                .YChannelSelector(ChannelSelector.G)          // green channel for Y‑displacement
                .Scale(20)                                    // displacement strength
                .In("SourceGraphic")                         // input image
                .Result("dispResult")
                .Build()
            .Build();

        // 3. Attach the filter to a rectangle so we can see the effect
        var rect = new RectangleBuilder()
            .X(10).Y(10).Width(200).Height(150)
            .Fill("lightblue")
            .Filter("url(#dispMap)")
            .Build();

        // 4. Add filter and shape to the document root
        doc.RootElement.AppendChild(filter);
        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG
        doc.Save("DisplacementMap.svg");
        Console.WriteLine("SVG with feDisplacementMap saved.");
    }
}
