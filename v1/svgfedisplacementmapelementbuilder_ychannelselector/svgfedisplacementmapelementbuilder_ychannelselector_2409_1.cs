using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build an <feDisplacementMap> element
        var dispMap = new SVGFEDisplacementMapElementBuilder()
                         // use the Red channel for X‑displacement
                         .XChannelSelector(ChannelSelector.R)
                         // use the Green channel for Y‑displacement
                         .YChannelSelector(ChannelSelector.G)
                         // optional: how strong the displacement is
                         .Scale(20);

        // 3. Put the primitive into a <filter> element
        var filter = new FilterBuilder()
                         .Id("myDisp")
                         .Add(dispMap);          // adds the built <feDisplacementMap>

        // 4. Add the filter to the SVG root
        doc.Root.AppendChild(filter.Build());

        // 5. Create a rectangle that will use the filter
        var rect = new RectBuilder()
                       .X(10).Y(10).Width(200).Height(100)
                       .Fill("orange")
                       .Filter("url(#myDisp)");

        doc.Root.AppendChild(rect.Build());

        // 6. Save the result
        doc.Save("DisplacementMap.svg");
    }
}
