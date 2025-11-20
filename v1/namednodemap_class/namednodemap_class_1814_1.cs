using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Dom;                 // DOM element classes
using Aspose.Svg.Collections;         // NamedNodeMap

class NamedNodeMapDemo
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");

        // Get the first <rect> element (any element works)
        var rect = (SVGRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // The element’s attribute collection is a NamedNodeMap
        NamedNodeMap attrs = rect.Attributes;

        // 1️⃣ List existing attributes
        Console.WriteLine($"Attributes count: {attrs.Length}");
        for (int i = 0; i < attrs.Length; i++)
        {
            var attr = attrs[i];                     // indexer by int
            Console.WriteLine($"{attr.Name} = {attr.Value}");
        }

        // 2️⃣ Read a specific attribute by name
        var fillAttr = attrs.GetNamedItem("fill");
        Console.WriteLine($"Current fill: {fillAttr?.Value}");

        // 3️⃣ Add / replace an attribute
        var newFill = doc.CreateAttribute("fill");
        newFill.Value = "orange";
        attrs.SetNamedItem(newFill);                  // replaces existing “fill”

        // 4️⃣ Remove an attribute
        attrs.RemoveNamedItem("stroke");

        // Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
