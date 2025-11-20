using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new Document("sample.svg");

        // Prepare an XPath expression – count all <circle> elements
        string xpath = "count(//svg:circle)";

        // Resolve the "svg" prefix to the SVG namespace URI
        IXPathNSResolver resolver = doc.CreateNSResolver(doc.DocumentElement);
        resolver.LookupNamespaceURI("svg");   // not used directly, just required by API

        // Evaluate the expression; ask for a NUMBER result
        IXPathResult result = doc.Evaluate(
            xpath,                     // expression
            doc.DocumentElement,       // context node
            resolver,                  // namespace resolver
            XPathResultType.Number,    // desired result type
            null);                     // no reusable result object

        // 1️⃣  Inspect the type of the result
        Console.WriteLine($"Result type: {result.ResultType}");

        // 2️⃣  Because we asked for a Number, we can read NumberValue safely
        if (result.ResultType == XPathResultType.Number)
        {
            Console.WriteLine($"Number of circles: {result.NumberValue}");
        }
    }
}
