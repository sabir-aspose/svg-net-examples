using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class ExclusionBlendDemo
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Define a <filter> element that will hold the feBlend primitive
        var filter = (SVGFilterElement)doc.CreateElementNS(SVGDocument.SVG_NAMESPACE, "filter");
        filter.SetAttribute("id", "exclFilter");
        doc.RootElement.AppendChild(filter);

        // 3. Create the <feBlend> element
        var blend = (SVGFEBlendElement)doc.CreateElementNS(SVGDocument.SVG_NAMESPACE, "feBlend");
        //   – first input: the source graphic
        blend.In1.BaseVal = "SourceGraphic";
        //   – second input: the background image (for demo we reuse the source)
        blend.In2.BaseVal = "SourceGraphic";
        //   – set the blend mode to “exclusion”
        blend.Mode.BaseVal = SVGFEBlendElement.SVG_FEBLEND_MODE_EXCLUSION;
        //   – optional result name
        blend.Result.BaseVal = "blended";

        filter.AppendChild(blend);

        // 4. Apply the filter to a rectangle so we can see the effect
        var rect = (SVGRectElement)doc.CreateElementNS(SVGDocument.SVG_NAMESPACE, "rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "red");
        rect.SetAttribute("filter", "url(#exclFilter)");
        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG
        doc.Save("exclusion_blend.svg");
        Console.WriteLine("SVG with exclusion blend saved.");
    }
}
