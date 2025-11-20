using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // Load a simple SVG document.
        var doc = new Document("sample.svg");          // any valid SVG file

        // Obtain an XPath evaluator from the document.
        IXPathEvaluator evaluator = (IXPathEvaluator)doc;

        // Build a namespace resolver (not needed for this example, but required by the API).
        IXPathNSResolver resolver = evaluator.CreateNSResolver(doc.DocumentElement);

        // Evaluate an XPath that selects the first <rect> element.
        IXPathResult result = evaluator.Evaluate(
            expression: "//svg:rect[1]",
            contextNode: doc,
            resolver: resolver,
            type: XPathResultType.FirstOrderedNode,   // we want a single node result
            result: null);

        // Use the result – here we read the single node (if any).
        Node rectNode = result.SingleNodeValue;
        if (rectNode != null)
        {
            Console.WriteLine("Found a <rect> element with id: " +
                              rectNode.Attributes["id"]?.Value);
        }
        else
        {
            Console.WriteLine("No <rect> element found.");
        }

        // Example of a boolean XPath: does the SVG contain any <circle>?
        IXPathResult boolResult = evaluator.Evaluate(
            expression: "boolean(//svg:circle)",
            contextNode: doc,
            resolver: resolver,
            type: XPathResultType.Boolean,
            result: null);

        Console.WriteLine("Contains <circle>: " + boolResult.BooleanValue);
    }
}
