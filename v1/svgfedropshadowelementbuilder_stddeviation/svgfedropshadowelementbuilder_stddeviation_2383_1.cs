using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Dom;

class DropShadowDemo
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // 2. Create a <defs> section to hold the filter.
        var defs = doc.CreateElement("defs");
        root.AppendChild(defs);

        // 3. Build the <filter> element.
        var filter = doc.CreateElement("filter");
        filter.SetAttribute("id", "myDropShadow");
        defs.AppendChild(filter);

        // 4. Build the <feDropShadow> primitive.
        var dropShadow = (SVGFEDropShadowElement)doc.CreateElement("feDropShadow");
        filter.AppendChild(dropShadow);

        // 5. Set the blur radius (stdDeviation) – 4px horizontally, 2px vertically.
        dropShadow.SetStdDeviation(4f, 2f);

        // Optional: set other attributes (dx, dy, flood‑color, etc.).
        dropShadow.SetAttribute("dx", "3");
        dropShadow.SetAttribute("dy", "3");
        dropShadow.SetAttribute("flood-color", "black");
        dropShadow.SetAttribute("flood-opacity", "0.5");

        // 6. Apply the filter to a rectangle so we can see the effect.
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "orange");
        rect.SetAttribute("filter", "url(#myDropShadow)");
        root.AppendChild(rect);

        // 7. Save the SVG.
        doc.Save("DropShadow.svg");
        Console.WriteLine("SVG with drop‑shadow saved.");
    }
}
