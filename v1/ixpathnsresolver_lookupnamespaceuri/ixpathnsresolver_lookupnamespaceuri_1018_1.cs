using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (any SVG that uses the "svg" prefix)
        Document doc = new Document("sample.svg");

        // 2. Get the element that will be the context node for the resolver
        Node root = doc.DocumentElement;          // <svg …> element

        // 3. Create a namespace‑resolver that works like DOM Level‑3 lookupNamespaceURI
        IXPathNSResolver nsResolver = doc.CreateNSResolver(root);

        // 4. Ask the resolver for the URI bound to the "svg" prefix
        string svgNs = nsResolver.LookupNamespaceURI("svg");

        // 5. Output the result (null if the prefix is not declared)
        Console.WriteLine($"Prefix \"svg\" → Namespace URI: {svgNs ?? "not found"}");
    }
}
