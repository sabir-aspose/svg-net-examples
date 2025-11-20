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

        // 2. Define an XPath that counts all <circle> elements
        string xpath = "count(//svg:circle)";

        // 3. Evaluate the expression and ask for a Number result
        IXPathResult result = doc.Evaluate(
            expression: xpath,
            contextNode: doc,               // start from the document root
            resolver: null,                 // no namespace resolver needed for this simple case
            type: XPathResultType.Number,   // we want the result as a double
            result: null);                  // let the API create the result object

        // 4. Verify the type that was actually returned
        Console.WriteLine($"Result type: {result.ResultType}");   // should be Number

        // 5. Retrieve the numeric value (the count of <circle> elements)
        double circleCount = result.NumberValue;
        Console.WriteLine($"Number of <circle> elements: {circleCount}");
    }
}
