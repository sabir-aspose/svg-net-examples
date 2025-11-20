using System;
using Aspose.Svg;
using Aspose.Svg.Collections;   // for NamedNodeMap
using Aspose.Svg.Dom;           // for Document, Element, Attr

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains an xlink:href attribute
        var doc = new Document("sample.svg");          // ← your SVG file
        var root = doc.RootElement;                    // <svg> element

        // Find the first <image> element (it has an xlink:href attribute)
        var image = (Element)root.GetElementsByTagName("image")[0];

        // The attribute map of the element
        NamedNodeMap attrs = image.Attributes;

        // Namespace URI for the XLink namespace
        const string xlinkNs = "http://www.w3.org/1999/xlink";

        // Retrieve the attribute by namespace + local name
        Attr hrefAttr = attrs.GetNamedItemNS(xlinkNs, "href");

        if (hrefAttr != null)
            Console.WriteLine($"xlink:href = {hrefAttr.Value}");
        else
            Console.WriteLine("Attribute not found.");
    }
}
