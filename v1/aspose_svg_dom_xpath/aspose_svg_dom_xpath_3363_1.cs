using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;   // <-- XPath‑related interfaces

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (the DOM tree)
        var svgDoc = new Document("sample.svg");

        // 2. Obtain an XPath evaluator from the document root
        //    (IXPathEvaluator is implemented by DOM nodes)
        IXPathEvaluator evaluator = (IXPathEvaluator)svgDoc;

        // 3. Compile the XPath expression you want to run.
        //    Example: select all <circle> elements that have a radius > 50.
        IXPathExpression expr = evaluator.Compile("//svg:circle[@r > 50]");

        // 4. (Optional) Create a namespace resolver if the SVG uses a prefix.
        //    Here we bind the "svg" prefix to the SVG namespace URI.
        IXPathNSResolver nsResolver = evaluator.CreateNSResolver(svgDoc.DocumentElement);
        nsResolver.AddNamespace("svg", "http://www.w3.org/2000/svg");

        // 5. Evaluate the expression against the document.
        //    The result is an IXPathResult that can be enumerated as a node set.
        IXPathResult result = expr.Evaluate(svgDoc, nsResolver);

        // 6. Walk through the returned nodes (if any) and do something with them.
        foreach (Node node in result.AsNodeSet())
        {
            // Cast to Element to access element‑specific members
            var element = (Element)node;
            Console.WriteLine($"Found <circle> with id = {element.GetAttribute("id")}");
        }
    }
}
