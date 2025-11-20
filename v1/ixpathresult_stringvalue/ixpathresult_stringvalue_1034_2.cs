using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any simple SVG will do)
        Document svgDoc = new Document("sample.svg");

        // 2. Evaluate an XPath that returns a string.
        //    Here we ask for the text content of the first <title> element.
        //    The result type is explicitly set to String.
        IXPathResult xpathResult = svgDoc.Evaluate(
            expression: "string(//svg:title)",
            contextNode: svgDoc.RootElement,
            resolver: null,                 // no namespace prefixes used
            type: XPathResultType.String,   // we want a string result
            result: null);                  // let the API create the result object

        // 3. Retrieve the string value.  This will succeed because we asked for a
        //    String result; otherwise a DOMException would be thrown.
        string titleText = xpathResult.StringValue;

        Console.WriteLine($"SVG title: {titleText}");
    }
}
