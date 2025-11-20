using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new Document("sample.svg");

        // 2. Cast the document to IXPathEvaluator
        var evaluator = (IXPathEvaluator)doc;

        // 3. Create a namespace resolver from the document element
        //    (the resolver will map the "svg" prefix to the SVG namespace)
        var resolver = evaluator.CreateNSResolver(doc.DocumentElement);

        // 4. Compile the XPath expression once
        //    Example: select all <path> elements in the SVG namespace
        var xpath = "//svg:path";
        IXPathExpression expr = evaluator.CreateExpression(xpath, resolver);

        // 5. Evaluate the compiled expression – we ask for an ANY result
        var result = expr.Evaluate(
            contextNode: doc,               // start from the document root
            type: XPathResultType.Any,      // let the engine decide the best type
            result: null);                  // no reusable result object

        // 6. The result can be inspected; here we just print the node count
        Console.WriteLine($"Found {result.NumberValue} nodes (if result is a node set).");
    }
}
