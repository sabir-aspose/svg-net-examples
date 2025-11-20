using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG will do – the example only needs a root element)
        Document svgDoc = new Document("sample.svg");

        // The Document itself implements IXPathEvaluator, so we can cast it
        IXPathEvaluator evaluator = (IXPathEvaluator)svgDoc;

        // XPath expression that returns a boolean:
        //   true  if the document contains more than two <circle> elements
        string expr = "count(//circle) > 2";

        // Evaluate the expression, asking for a Boolean result.
        // XPathResultType.Boolean is the enum value that tells the evaluator to coerce the result.
        IXPathResult result = evaluator.Evaluate(
            expr,                     // the XPath expression
            svgDoc.RootElement,       // context node (the <svg> element)
            null,                     // namespace resolver – not needed here
            XPathResultType.Boolean, // we want a Boolean result
            null);                    // result object – not used for Boolean

        // Retrieve the boolean value. No exception is thrown because we asked for a Boolean.
        bool hasManyCircles = result.BooleanValue;

        Console.WriteLine($"Document has more than two circles: {hasManyCircles}");
    }
}
