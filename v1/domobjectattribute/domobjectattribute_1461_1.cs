using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SvgDocument();

        // 2. Create a <rect> element.
        var rect = (SvgRectElement)doc.CreateElement("rect");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "lightgray");

        // 3. Create a custom attribute (e.g., data‑info) using CreateAttribute.
        Attr customAttr = doc.CreateAttribute("data-info");
        customAttr.Value = "Sample attribute";

        // 4. Attach the attribute to the <rect> element.
        rect.Attributes.SetNamedItem(customAttr);

        // 5. Add the rectangle to the document root.
        doc.DocumentElement.AppendChild(rect);

        // 6. Retrieve the attribute value via the DOM API.
        string value = rect.GetAttribute("data-info");
        Console.WriteLine($"data‑info = {value}");   // prints: data‑info = Sample attribute

        // 7. Optional: check existence.
        bool hasAttr = rect.HasAttribute("data-info");
        Console.WriteLine($"Has data‑info? {hasAttr}");
    }
}
