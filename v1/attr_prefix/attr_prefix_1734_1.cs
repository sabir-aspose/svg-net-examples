using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <image> element.
        var image = (SVGImageElement)doc.CreateElementNS(
            "http://www.w3.org/2000/svg", "image");
        doc.RootElement.AppendChild(image);

        // 3. Set a namespaced attribute using SetAttributeNS.
        //    The qualified name "xlink:href" contains the prefix "xlink".
        image.SetAttributeNS(
            "http://www.w3.org/1999/xlink",   // namespace URI
            "xlink:href",                     // qualified name (prefix:name)
            "picture.png");                   // attribute value

        // 4. Retrieve the attribute node we just created.
        //    The attribute collection is exposed through the Attributes property.
        Attr hrefAttr = image.Attributes.GetNamedItem("href") as Attr;

        // 5. Read the prefix – it should be "xlink".
        Console.WriteLine($"Attribute name : {hrefAttr.Name}");
        Console.WriteLine($"Attribute value: {hrefAttr.Value}");
        Console.WriteLine($"Namespace prefix: {hrefAttr.Prefix ?? "(none)"}");
    }
}
