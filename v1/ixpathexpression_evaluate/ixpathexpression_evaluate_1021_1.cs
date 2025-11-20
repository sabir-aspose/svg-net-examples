using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        Document doc = new Document("sample.svg");

        // 2. Obtain an XPath evaluator from the document (Document implements IXPathEvaluator)
        IXPathEvaluator evaluator = (IXPathEvaluator)doc;

        // 3. Create a namespace‑resolver based on the document root (optional, but useful when prefixes are used)
        IXPathNSResolver resolver = evaluator.CreateNSResolver(doc.DocumentElement);

        // 4. Compile the XPath expression once
        //    Here we ask “are there any <circle> elements?” – a Boolean result.
        IXPathExpression expr = evaluator.CreateExpression("boolean(//svg:circle)", resolver);

        // 5. Evaluate the compiled expression.
        //    - context node: the whole document (doc)
        //    - result type: Boolean
        //    - result object: null (no reusable result object)
        IXPathResult result = expr.Evaluate(doc, XPathResultType.Boolean, null);

        // 6. Read the Boolean value from the result
        bool hasCircle = result.BooleanValue;

        Console.WriteLine(hasCircle
            ? "The SVG contains at least one <circle> element."
            : "No <circle> elements were found.");
    }
}
