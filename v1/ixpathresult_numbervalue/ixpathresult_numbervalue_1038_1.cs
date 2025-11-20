using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any SVG will do)
        var doc = new Document("sample.svg");

        // 2. Obtain an XPath evaluator from the document.
        //    The Document implements IXPathEvaluator, so a cast is enough.
        IXPathEvaluator evaluator = (IXPathEvaluator)doc;

        // 3. Evaluate an XPath expression that returns a number.
        //    Here we count all <circle> elements in the SVG.
        IXPathResult result = evaluator.Evaluate(
            "count(//svg:circle)",   // XPath expression
            doc.DocumentElement,    // context node
            null,                   // namespace resolver (null = default)
            XPathResultType.Number, // we request a numeric result
            null);                  // result object (not used)

        // 4. Retrieve the numeric value via NumberValue.
        double circleCount = result.NumberValue;

        Console.WriteLine($"Number of <circle> elements: {circleCount}");
    }
}
