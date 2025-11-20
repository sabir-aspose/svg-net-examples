using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new Document("sample.svg");          // any SVG file

        // 2. Obtain an XPath evaluator from the document
        IXPathEvaluator evaluator = (IXPathEvaluator)doc;

        // 3. Create a namespace resolver (needed if the SVG uses namespaces)
        IXPathNSResolver resolver = evaluator.CreateNSResolver(doc.DocumentElement);

        // 4. Evaluate an XPath that returns an iterator over <path> elements
        //    XPathResultType.OrderedNodeIterator is one of the iterator types.
        IXPathResult result = evaluator.Evaluate(
            "//svg:path",                // XPath expression
            doc,                         // context node
            resolver,                    // namespace resolver
            XPathResultType.OrderedNodeIterator,
            null);                       // result object (not used here)

        // 5. Walk through the nodes using IterateNext()
        Node node;
        while ((node = result.IterateNext()) != null)
        {
            // Example: print the element name and its "id" attribute (if any)
            Console.WriteLine($"Element: {node.NodeName}");
            if (node is Element el && el.HasAttribute("id"))
                Console.WriteLine($"  id = {el.GetAttribute("id")}");
        }
    }
}
