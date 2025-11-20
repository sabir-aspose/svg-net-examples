using Aspose.Svg;
using Aspose.Svg.Filters;

class DisplacementMapDemo
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SVGDocument();

        // 2. Create a <filter> element and add it to <defs>.
        var defs = doc.RootElement.AppendChild(doc.CreateElement("defs"));
        var filter = (SVGFilterElement)defs.AppendChild(doc.CreateElement("filter"));
        filter.SetAttribute("id", "dispMap");

        // 3. Create the <feDisplacementMap> primitive.
        var disp = (SVGFEDisplacementMapElement)filter.AppendChild(
                     doc.CreateElement("feDisplacementMap"));

        // 4. Basic required attributes.
        disp.In1 = new SVGAnimatedString("SourceGraphic");   // first input
        disp.In2 = new SVGAnimatedString("SourceAlpha");    // second input
        disp.SetAttribute("scale", "20");                  // displacement amount

        // 5. Choose which channel drives the Y‑displacement.
        // Here we use the Green channel of the second input.
        disp.YChannelSelector = SVGFEDisplacementMapElement.SVG_CHANNEL_G;

        // (Optional) choose X‑channel – e.g., Red.
        disp.XChannelSelector = SVGFEDisplacementMapElement.SVG_CHANNEL_R;

        // 6. Apply the filter to a rectangle so we can see the effect.
        var rect = (SVGRectElement)doc.RootElement.AppendChild(doc.CreateElement("rect"));
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "200");
        rect.SetAttribute("fill", "orange");
        rect.SetAttribute("filter", "url(#dispMap)");

        // 7. Save the result.
        doc.Save("DisplacementMap.svg");
    }
}
