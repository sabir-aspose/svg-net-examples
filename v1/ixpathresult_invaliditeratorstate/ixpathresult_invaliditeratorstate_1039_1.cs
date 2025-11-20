using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document.
        var doc = new SVGDocument("sample.svg");

        // 2. Create an XPath evaluator for the document.
        IXPathEvaluator evaluator = doc.CreateXPathEvaluator();

        // 3. Evaluate an XPath that returns a node iterator.
        //    The expression selects all <circle> elements.
        IXPathResult result = evaluator.Evaluate(
            "//svg:circle",               // XPath expression
            doc.DocumentElement,         // context node
            null,                        // namespace resolver (null = default)
            XPathResultType.UnorderedNodeIterator);

        // At this point the iterator is valid.
        Console.WriteLine($"Invalid iterator state? {result.InvalidIteratorState}");

        // 4. Modify the document – e.g., add a new <circle>.
        var newCircle = doc.CreateElementNS("http://www.w3.org/2000/svg", "circle");
        newCircle.SetAttribute("cx", "50");
        newCircle.SetAttribute("cy", "50");
        newCircle.SetAttribute("r",  "20");
        doc.DocumentElement.AppendChild(newCircle);

        // 5. After the modification the previously obtained iterator may be invalid.
        Console.WriteLine($"Invalid iterator state after change? {result.InvalidIteratorState}");
    }
}
