using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Dom;          // for creating DOM nodes
using Aspose.Svg.Drawing;     // for Color (optional)

class BlendSaturationDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Define a filter element
        var filter = (SVGFilterElement)doc.CreateElementNS(SVGNamespace.SVG, "filter");
        filter.SetAttribute("id", "satBlend");

        // 3. Create the <feBlend> element
        var blend = (SVGFEBlendElement)doc.CreateElementNS(SVGNamespace.SVG, "feBlend");
        blend.In1 = "SourceGraphic";   // first input
        blend.In2 = "SourceAlpha";     // second input (any other source works)
        // 4. Set the blend mode to “saturation”
        //    Mode is an SVGAnimatedEnumeration – we assign its BaseVal.
        blend.Mode.BaseVal = SVGFEBlendElement.SVG_FEBLEND_MODE_SATURATION;

        // 5. Assemble the filter
        filter.AppendChild(blend);
        doc.RootElement.AppendChild(filter);

        // 6. Draw a rectangle that uses the filter
        var rect = (SVGRectElement)doc.CreateElementNS(SVGNamespace.SVG, "rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "#ff6600");          // orange base color
        rect.SetAttribute("filter", "url(#satBlend)"); // apply the filter
        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG (or render it)
        doc.Save("BlendSaturation.svg");
        Console.WriteLine("SVG with saturation blend saved.");
    }
}
