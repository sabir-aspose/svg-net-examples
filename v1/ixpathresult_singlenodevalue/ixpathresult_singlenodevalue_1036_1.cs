using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple SVG will do)
        var doc = new Document("sample.svg");

        // Prepare an XPath evaluator from the document
        IXPathEvaluator evaluator = (IXPathEvaluator)doc;

        // Resolve namespaces (SVG uses the default namespace)
        IXPathNSResolver resolver = evaluator.CreateNSResolver(doc.DocumentElement);

        // XPath that selects the first <rect> element
        const string xpath = "//svg:rect";

        // Evaluate the expression asking for a single node result
        IXPathResult result = evaluator.Evaluate(
            xpath,               // expression
            doc,                 // context node
            resolver,            // namespace resolver
            XPathResultType.FirstOrderedNode, // result type that allows SingleNodeValue
            null);               // no reusable result object

        // Retrieve the node (may be null if no <rect> exists)
        Node node = result.SingleNodeValue;

        if (node != null)
        {
            Console.WriteLine("Found a <rect> element with id: " + node.Attributes["id"]?.Value);
        }
        else
        {
            Console.WriteLine("No <rect> element found.");
        }
    }
}
