using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new Document("sample.svg");   // <-- your SVG file

        // Cast the Document to IXPathEvaluator (the interface that performs XPath work)
        IXPathEvaluator evaluator = (IXPathEvaluator)doc;

        // Build a namespace resolver from the document root (needed if the XPath uses prefixes)
        IXPathNSResolver resolver = evaluator.CreateNSResolver(doc.DocumentElement);

        // XPath expression – count how many <circle> elements exist
        string xpath = "count(//svg:circle)";

        // Evaluate the expression; we ask for a number result
        IXPathResult result = evaluator.Evaluate(
            expression: xpath,
            contextNode: doc,          // whole document is the context
            resolver: resolver,
            type: XPathResultType.Number,
            result: null);             // we do not reuse a result object

        // The numeric value is available via the NumberValue property (not shown in the
        // extracted docs, but typical for IXPathResult). For this minimal demo we just
        // print the raw result object.
        Console.WriteLine($"Number of <circle> elements: {result}");
    }
}
