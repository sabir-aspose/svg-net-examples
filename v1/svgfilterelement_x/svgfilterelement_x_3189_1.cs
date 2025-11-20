using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. <defs> – container for definitions (filters, gradients, etc.)
        var defs = (SVGDefsElement)doc.CreateElementNS(SVGNamespace.SVG, "defs");
        doc.RootElement.AppendChild(defs);

        // 3. Create the <filter> element (SVGFilterElement)
        var filter = (SVGFilterElement)doc.CreateElementNS(SVGNamespace.SVG, "filter");
        filter.SetAttribute("id", "myBlur");

        // ---- "X" – set the horizontal offset of the filter region ----
        // The attribute name is "x" (lower‑case) in SVG.
        filter.Attributes["x"]?.Value = "0%";          // overwrite if already present
        // If the attribute does not exist yet, add it:
        if (!filter.Attributes.ContainsKey("x"))
            filter.Attributes.SetNamedItem(doc.CreateAttribute("x", "0%"));

        // (Similarly you can set the vertical offset "y")
        filter.Attributes["y"]?.Value = "0%";

        // 4. Add a primitive – a simple Gaussian blur
        var blur = (SVGFEGaussianBlurElement)doc.CreateElementNS(SVGNamespace.SVG, "feGaussianBlur");
        blur.SetAttribute("in", "SourceGraphic");
        blur.SetAttribute("stdDeviation", "4");
        filter.AppendChild(blur);

        // 5. Append the filter to <defs>
        defs.AppendChild(filter);

        // 6. Use the filter on a rectangle
        var rect = (SVGRectElement)doc.CreateElementNS(SVGNamespace.SVG, "rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "steelblue");
        rect.SetAttribute("filter", "url(#myBlur)");
        doc.RootElement.AppendChild(rect);

        // 7. Save the result
        doc.Save("filter_example.svg");
        Console.WriteLine("SVG with filter saved.");
    }
}
