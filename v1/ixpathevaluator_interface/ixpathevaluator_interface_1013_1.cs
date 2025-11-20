using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SvgDocument("sample.svg");

        // 2. The document itself implements IXPathEvaluator
        IXPathEvaluator evaluator = (IXPathEvaluator)doc;

        // 3. Build a namespace resolver from the document element
        //    (so the prefix "svg" used in the XPath is resolved correctly)
        IXPathNSResolver resolver = evaluator.CreateNSResolver(doc.DocumentElement);

        // 4. Compile an XPath expression – here we test whether the SVG
        //    contains more than two <rect> elements.
        IXPathExpression expr = evaluator.CreateExpression(
            "count(//svg:rect) > 2",   // XPath string
            resolver);                // namespace resolver

        // 5. Evaluate the compiled expression. We ask for a Boolean result.
        IXPathResult result = expr.Evaluate(
            doc.DocumentElement,      // context node
            XPathResultType.Boolean, // expected result type
            null);                    // optional result object (not used)

        // 6. Read the Boolean value from the result
        bool hasManyRects = result.BooleanValue;

        Console.WriteLine($"SVG has more than two <rect> elements: {hasManyRects}");
    }
}
