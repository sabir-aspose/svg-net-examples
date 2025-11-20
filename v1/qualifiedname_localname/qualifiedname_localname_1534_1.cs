using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;                 // <svg> element

        // 2. Add an attribute with a namespace (e.g., xlink:href)
        const string xlinkNs = "http://www.w3.org/1999/xlink";
        root.SetAttributeNS(xlinkNs, "xlink:href", "image.png");

        // 3. Retrieve the attribute node
        Attr hrefAttr = root.GetAttributeNodeNS(xlinkNs, "href");

        // 4. Examine its qualified name
        QualifiedName qName = hrefAttr.Name;        // QualifiedName instance
        Console.WriteLine("Full name : " + qName.Name);        // xlink:href
        Console.WriteLine("Prefix    : " + qName.Prefix);      // xlink
        Console.WriteLine("Namespace : " + qName.NamespaceURI); // http://www.w3.org/1999/xlink
        Console.WriteLine("Local name: " + qName.LocalName);   // href
    }
}
