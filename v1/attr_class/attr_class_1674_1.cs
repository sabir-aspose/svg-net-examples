using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new empty document)
        Document doc = new Document();               // empty SVG document
        Element root = doc.CreateElement("svg");     // <svg> element
        doc.AppendChild(root);

        // 2. Create a new attribute (e.g., stroke="#ff0000")
        Attr strokeAttr = doc.CreateAttribute("stroke");
        strokeAttr.Value = "#ff0000";                // set the attribute value

        // 3. Attach the attribute to the element
        root.Attributes.SetNamedItem(strokeAttr);    // now OwnerElement != null

        // 4. Inspect the attribute
        Console.WriteLine($"Name      : {strokeAttr.Name}");
        Console.WriteLine($"Value     : {strokeAttr.Value}");
        Console.WriteLine($"Specified : {strokeAttr.Specified}");
        Console.WriteLine($"Owner     : {strokeAttr.OwnerElement?.NodeName}");
    }
}
