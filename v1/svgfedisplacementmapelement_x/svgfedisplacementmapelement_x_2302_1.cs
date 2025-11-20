using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Load a source SVG (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // 2. Create a <filter> element
        var filter = (SVGFilterElement)doc.CreateElementNS(SVGNamespace.SVG, "filter");
        filter.SetAttribute("id", "dispMap");
        root.AppendChild(filter);

        // 3. Build the <feDisplacementMap> primitive
        var dispMap = new SVGFEDisplacementMapElementBuilder()
            .In1("SourceGraphic")                     // first input
            .In2("DisplacementMap")                   // second input (must be defined elsewhere)
            .Scale(30)                                // displacement strength
            .XChannelSelector(SVGFEDisplacementMapElement.SVG_CHANNEL_R) // use Red channel for X
            .Build(filter);                           // attach to the filter

        // 4. Apply the filter to a rectangle (just to have something visible)
        var rect = (SVGRectElement)doc.CreateElementNS(SVGNamespace.SVG, "rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "200");
        rect.SetAttribute("fill", "url(#dispMap)"); // apply the filter
        root.AppendChild(rect);

        // 5. Save the result
        doc.Save("DisplacementMap.svg");
    }
}
