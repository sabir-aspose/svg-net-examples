using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load or create an empty SVG document
        var doc = new SVGDocument();

        // <defs> container for the filter
        var defs = doc.RootElement.AppendChild(doc.CreateElement("defs"));

        // Create a <filter> element
        var filter = defs.AppendChild(doc.CreateElement("filter"));
        filter.SetAttribute("id", "blendColorFilter");

        // Create the <feBlend> element
        var feBlend = filter.AppendChild(doc.CreateElement("feBlend")) as SVGFEBlendElement;

        // Set the required attributes
        feBlend.SetAttribute("in", "SourceGraphic");
        feBlend.SetAttribute("in2", "BackgroundImage");

        // Use the constant that corresponds to mode="color"
        // (the constant is a ushort; the API accepts it for the Mode property)
        feBlend.Mode = SVGFEBlendElement.SVG_FEBLEND_MODE_COLOR;

        // Apply the filter to a rectangle (just to have something visible)
        var rect = doc.RootElement.AppendChild(doc.CreateElement("rect"));
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "orange");
        rect.SetAttribute("filter", "url(#blendColorFilter)");

        // Save the SVG
        doc.Save("BlendColorExample.svg");
    }
}
