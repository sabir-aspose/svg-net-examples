using System;
using Aspose.Svg;                 // Core SVG API
using Aspose.Svg.Dom;            // Document‑related types

class Program
{
    static void Main()
    {
        // 1. Load an SVG file into an SVGDocument
        var doc = new SVGDocument("sample.svg");

        // 2. Get the root <svg> element
        SVGSVGElement root = doc.RootElement;

        // 3. Read some common attributes from the root element
        var attrs = root.Attributes;               // NamedNodeMap from SVGElement
        string width  = attrs.GetNamedItem("width")?.NodeValue?.ToString() ?? "unspecified";
        string height = attrs.GetNamedItem("height")?.NodeValue?.ToString() ?? "unspecified";

        Console.WriteLine($"Root <svg> size: {width} × {height}");

        // 4. (Optional) Change an attribute – e.g., set a new background colour
        var styleAttr = attrs.GetNamedItem("style");
        if (styleAttr == null)
        {
            // create a new style attribute if it does not exist
            root.SetAttribute("style", "background:#f0f0f0");
        }
        else
        {
            // append to the existing style string
            styleAttr.NodeValue = styleAttr.NodeValue + ";background:#f0f0f0";
        }

        // 5. Save the modified SVG back to disk
        doc.Save("sample_modified.svg");
    }
}
