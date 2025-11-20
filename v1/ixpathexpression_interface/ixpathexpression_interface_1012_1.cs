using System;
using Aspose.Svg;                     // core Aspose.SVG types
using Aspose.Svg.Dom;                 // Node, Document, etc.
using Aspose.Svg.Dom.XPath;           // IXPathEvaluator, IXPathExpression, IXPathResult, XPathResultType

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new Document("sample.svg");          // any SVG file

        // 2. Obtain the XPath evaluator from the document (Document implements IXPathEvaluator)
        var evaluator = (IXPathEvaluator)doc;

        // 3. Create a namespace‑resolver for the document (needed if the SVG uses namespaces)
        IXPathNSResolver resolver = evaluator.CreateNSResolver(doc.DocumentElement);

        // 4. Compile the XPath expression once
        //    Example: count all <rect> elements in the SVG
        IXPathExpression expr = evaluator.CreateExpression("count(//svg:rect)", resolver);

        // 5. Evaluate the compiled expression – we ask for a Number result
        IXPathResult result = expr.Evaluate(
                                doc,                     // context node
                                XPathResultType.Number, // expected result type
                                null);                   // optional result object (not used here)

        // 6. Read the numeric value (the count)
        Console.WriteLine($"Number of <rect> elements: {result.NumberValue}");
    }
}
