using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class OverlayBlendExample
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a simple rectangle that will be the source graphic
        var rect = (SVGRectElement)doc.CreateElementNS(SVGNamespace.SVG, "rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "red");
        doc.RootElement.AppendChild(rect);

        // 3. Create a <filter> element
        var filter = (SVGFilterElement)doc.CreateElementNS(SVGNamespace.SVG, "filter");
        filter.SetAttribute("id", "overlayFilter");
        doc.RootElement.AppendChild(filter);

        // 4. Build an <feBlend> element with the overlay mode
        var blendBuilder = new SVGFEBlendElementBuilder(doc);
        blendBuilder
            .In1("SourceGraphic")          // first input (the rectangle)
            .In2("BackgroundImage")       // second input (the backdrop)
            .Mode(BlendMode.Overlay)      // <-- use the overlay mode
            .Result("blended");           // name of the output of this primitive

        // 5. Append the built <feBlend> to the filter
        filter.AppendChild(blendBuilder.Element);

        // 6. Apply the filter to the rectangle
        rect.SetAttribute("filter", "url(#overlayFilter)");

        // 7. Save the SVG
        doc.Save("OverlayBlend.svg");
    }
}
