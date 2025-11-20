using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a filter that uses feDisplacementMap
        var filter = new FilterBuilder()
            .Id("dispMap")
            // The first input (SourceGraphic) is implicit – we only need the second one.
            .AddChild(
                new SVGFEDisplacementMapElementBuilder()
                    .XChannelSelector(ChannelSelector.R)          // use Red channel for X‑offset
                    .YChannelSelector(ChannelSelector.A)          // use Alpha channel for Y‑offset
                    .Scale(20)                                    // displacement amount
                    .Build())
            .Build();

        // 3. Add the filter definition to <defs>
        var defs = new SVGDefsElement(doc);
        defs.AppendChild(filter);
        doc.RootElement.AppendChild(defs);

        // 4. Create a rectangle that will be filtered
        var rect = new SVGRectElement(doc)
        {
            X = 10, Y = 10, Width = 200, Height = 100,
            Fill = new SVGColor("orange")
        };
        // Apply the filter by reference
        rect.SetAttribute("filter", "url(#dispMap)");
        doc.RootElement.AppendChild(rect);

        // 5. (Optional) read back the YChannelSelector value
        var dispMap = (SVGFEDisplacementMapElement)filter.FirstChild;
        ushort yChannel = dispMap.YChannelSelector.BaseVal; // returns one of the SVG_CHANNEL_* constants
        System.Console.WriteLine($"Y‑channel selector constant: {yChannel}");

        // 6. Save the SVG
        doc.Save("DisplacementMap.svg");
    }
}
