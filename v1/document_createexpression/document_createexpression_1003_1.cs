using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any valid SVG file)
        Document doc = new Document("sample.svg");

        // 2. Simple resolver – no namespaces are needed for this example.
        //    If your XPath uses prefixes (e.g., "svg:path"), implement IXPathNSResolver
        //    and return the proper namespace URI for each prefix.
        IXPathNSResolver resolver = null;   // null works when the XPath has no prefixes

        // 3. Compile the XPath expression once
        //    Example: select all <circle> elements
        IXPathExpression expr = doc.CreateExpression("//circle", resolver);

        // 4. The compiled expression can now be reused:
        //    var nodes = expr.Evaluate(doc);   // (evaluation method not shown in the extracted docs)
        Console.WriteLine("XPath expression compiled successfully.");
    }
}
