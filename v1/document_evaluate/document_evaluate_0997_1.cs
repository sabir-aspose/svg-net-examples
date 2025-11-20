using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (the file must exist on disk)
        Document doc = new Document("example.svg");

        // 2. XPath expression – count how many <rect> elements are present
        string xpath = "count(//rect)";

        // 3. Evaluate the expression.
        //    - context node : the document itself
        //    - resolver     : null (no namespace prefixes are used)
        //    - result type  : Number (we expect a numeric result)
        //    - result object: null (no reusable result object)
        IXPathResult rawResult = doc.Evaluate(
            xpath,
            doc,               // context node
            null,              // namespace resolver (not needed here)
            XPathResultType.Number,
            null);             // reusable result – not required

        // 4. The returned IXPathResult can be inspected via ToString()
        //    (or cast to a concrete result type if you need the exact value).
        Console.WriteLine($"Number of <rect> elements: {rawResult}");
    }
}
