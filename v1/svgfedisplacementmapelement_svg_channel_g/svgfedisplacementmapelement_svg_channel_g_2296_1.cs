using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Create a <filter> element and add it to <defs>
        var defs   = doc.CreateElement("defs");
        var filter = doc.CreateElement("filter");
        filter.SetAttribute("id", "disp");
        defs.AppendChild(filter);
        doc.RootElement.AppendChild(defs);

        // 3. Build an <feDisplacementMap> primitive
        var dispBuilder = new SVGFEDisplacementMapElementBuilder()
            .In1("SourceGraphic")          // input image
            .In2("DisplacementMap")        // map image (must be defined elsewhere)
            .Scale(20)                     // displacement amount
            .XChannelSelector(SVGFEDisplacementMapElement.SVG_CHANNEL_G) // use green channel for X
            .YChannelSelector(SVGFEDisplacementMapElement.SVG_CHANNEL_R); // use red channel for Y

        // 4. Append the built element to the filter
        filter.AppendChild(dispBuilder.Build());

        // 5. Apply the filter to a rectangle (just to show usage)
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "200");
        rect.SetAttribute("fill", "blue");
        rect.SetAttribute("filter", "url(#disp)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG
        doc.Save("displacement.svg");
    }
}
