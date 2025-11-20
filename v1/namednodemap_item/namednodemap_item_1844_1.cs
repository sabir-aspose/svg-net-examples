using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");          // <-- your SVG file
        var root = doc.RootElement;                      // <svg> element

        // The attribute collection of the element
        NamedNodeMap attrs = root.Attributes;            // NamedNodeMap

        Console.WriteLine($"Number of attributes: {attrs.Length}");

        // 1️⃣ Access by index (NamedNodeMap.Item)
        for (int i = 0; i < attrs.Length; i++)
        {
            Attr attr = attrs[i];                         // <-- Item indexer
            Console.WriteLine($"[{i}] {attr.Name} = {attr.Value}");
        }

        // 2️⃣ Access by name (string indexer) – just for illustration
        Attr widthAttr = attrs["width"];
        if (widthAttr != null)
            Console.WriteLine($"Width attribute value: {widthAttr.Value}");
    }
}
