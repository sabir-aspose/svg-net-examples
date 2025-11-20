using Aspose.Svg;
using Aspose.Svg.Filters;          // SVGFEBlendElement, SVGFilterElement
using Aspose.Svg.Dom;              // SVGDocument, SVGElement

class BlendNormalDemo
{
    static void Main()
    {
        // 1. Load or create an SVG document
        var doc = new SVGDocument();                     // empty document
        var root = doc.CreateElement("svg");
        doc.AppendChild(root);

        // 2. Create a <filter> element
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "normalBlend");

        // 3. Create a <feBlend> element
        var feBlend = (SVGFEBlendElement)doc.CreateElement("feBlend");

        //   – inputs (optional, just for illustration)
        feBlend.In1.BaseVal = "SourceGraphic";
        feBlend.In2.BaseVal = "BackgroundImage";

        // 4. Set the blending mode to “normal”
        feBlend.Mode.BaseVal = SVGFEBlendElement.SVG_FEBLEND_MODE_NORMAL;

        // 5. Assemble the filter
        filter.AppendChild(feBlend);
        root.AppendChild(filter);

        // 6. Apply the filter to a rectangle (demo purpose)
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "red");
        rect.SetAttribute("filter", "url(#normalBlend)");
        root.AppendChild(rect);

        // 7. Save the result
        doc.Save("NormalBlend.svg");
    }
}
