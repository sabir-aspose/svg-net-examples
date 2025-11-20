using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        Document doc = new Document();

        // 2. Add an element that declares a namespace (the usual SVG namespace).
        Element svg = doc.CreateElementNS(
            "http://www.w3.org/2000/svg",   // namespace URI
            "svg");                         // qualified name
        doc.AppendChild(svg);               // put the element into the document

        // 3. Build a namespace‑resolver that is anchored to the <svg> element.
        IXPathNSResolver nsResolver = doc.CreateNSResolver(svg);

        // 4. Use the resolver to look up the URI for the "svg" prefix.
        string nsUri = nsResolver.LookupNamespaceURI("svg");

        Console.WriteLine($"Prefix \"svg\" resolves to: {nsUri}");
        // Output: Prefix "svg" resolves to: http://www.w3.org/2000/svg
    }
}
