using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document.
        var doc = new SvgDocument("sample.svg");          // any SVG file

        // 2. Obtain the root element (a Node) – the context for the resolver.
        Node root = doc.DocumentElement;

        // 3. Get an XPath evaluator from the document.
        IXPathEvaluator evaluator = doc.CreateXPathEvaluator();

        // 4. Create a namespace‑resolver that knows the prefixes used in the SVG.
        IXPathNSResolver nsResolver = evaluator.CreateNSResolver(root);

        // 5. Compile an XPath that uses a prefix (e.g. the default "svg" prefix).
        //    The expression selects all <svg:path> elements.
        IXPathExpression expr = evaluator.CreateExpression(
            "//svg:path", nsResolver);

        // 6. Evaluate the expression relative to the root node.
        //    The result type `XPathResultType.Any` returns an IXPathResult.
        IXPathResult result = expr.Evaluate(root, XPathResultType.Any, null);

        // 7. Iterate over the nodes (if any) and print their IDs.
        while (result.IteratorNext())
        {
            Node node = result.IterateNext();
            Console.WriteLine(node.GetAttribute("id"));
        }
    }
}
