using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;
using Aspose.Svg.Drawing;

class BlendLuminosityDemo
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Background rectangle (blue)
        var bg = (SVGRectElement)doc.CreateElement("rect");
        bg.SetAttribute("x", "0");
        bg.SetAttribute("y", "0");
        bg.SetAttribute("width", "200");
        bg.SetAttribute("height", "200");
        bg.SetAttribute("fill", "#0000FF");   // blue
        doc.RootElement.AppendChild(bg);

        // 3. Source rectangle (red) – will receive the blend
        var src = (SVGRectElement)doc.CreateElement("rect");
        src.SetAttribute("x", "50");
        src.SetAttribute("y", "50");
        src.SetAttribute("width", "100");
        src.SetAttribute("height", "100");
        src.SetAttribute("fill", "#FF0000"); // red
        doc.RootElement.AppendChild(src);

        // 4. Define a filter with an <feBlend> primitive
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "luminosityBlend");

        var blend = (SVGFEBlendElement)doc.CreateElement("feBlend");
        // set the blend mode to “luminosity” using the constant
        blend.SetAttribute("mode", SVGFEBlendElement.SVG_FEBLEND_MODE_LUMINOSITY.ToString().ToLower());
        // the default inputs are SourceGraphic (src) over BackgroundImage (bg)
        filter.AppendChild(blend);
        doc.RootElement.AppendChild(filter);

        // 5. Apply the filter to the source rectangle
        src.SetAttribute("filter", "url(#luminosityBlend)");

        // Save the result (optional)
        doc.Save("luminosity_blend.svg");
    }
}
