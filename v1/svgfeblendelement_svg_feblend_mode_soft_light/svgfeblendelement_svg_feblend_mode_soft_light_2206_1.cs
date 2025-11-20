using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <filter> element that will hold the primitives
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "softLightFilter");
        doc.RootElement.AppendChild(filter);

        // 3. Create the <feBlend> primitive
        var blend = (SVGFEBlendElement)doc.CreateElement("feBlend");

        // Required inputs – you can change these to whatever you need
        blend.SetAttribute("in",  "SourceGraphic");   // first input
        blend.SetAttribute("in2", "BackgroundImage"); // second input

        // 4. Apply the soft‑light blend mode using the constant
        //    (the constant is a ushort; the attribute expects the string name,
        //     so we convert it to the corresponding SVG keyword.)
        blend.SetAttribute(
            "mode",
            SVGFEBlendElement.SVG_FEBLEND_MODE_SOFT_LIGHT.ToString()
        );

        // 5. Add the primitive to the filter
        filter.AppendChild(blend);

        // 6. (Optional) Apply the filter to a shape so you can see the effect
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "150");
        rect.SetAttribute("fill", "orange");
        rect.SetAttribute("filter", "url(#softLightFilter)");
        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG
        doc.Save("soft_light_example.svg");
    }
}
