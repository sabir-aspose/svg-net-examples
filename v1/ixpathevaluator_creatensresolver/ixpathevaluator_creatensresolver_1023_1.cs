using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (the Document class implements IXPathEvaluator)
        var svgDoc = new Document("sample.svg");

        // 2. Choose a node that will be the context for the XPath query.
        //    Here we use the root <svg> element.
        Node contextNode = svgDoc.DocumentElement;

        // 3. Cast the document to IXPathEvaluator.
        IXPathEvaluator evaluator = (IXPathEvaluator)svgDoc;

        // 4. Create a namespace resolver that works relative to the chosen node.
        IXPathNSResolver nsResolver = evaluator.CreateNSResolver(contextNode);

        // 5. Define an XPath that uses the SVG namespace prefix.
        //    The prefix “svg” is resolved by the resolver created above.
        string xpath = "//svg:rect";

        // 6. Evaluate the expression. We ask for any result type (the caller can
        //    later inspect the returned IXPathResult).
        IXPathResult result = evaluator.Evaluate(
            xpath,               // expression
            contextNode,         // context node
            nsResolver,          // namespace resolver
            XPathResultType.Any, // desired result type
            null);               // optional result object (not used here)

        // 7. Simple demonstration – print how many nodes were found.
        Console.WriteLine($"Found {result.NumberOfNodes} <svg:rect> elements.");
    }
}
