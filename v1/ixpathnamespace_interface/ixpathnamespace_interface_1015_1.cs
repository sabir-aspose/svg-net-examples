using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Create a namespace‑resolver that works from the document element
        IXPathNSResolver nsResolver = doc.CreateNSResolver(doc.DocumentElement);

        // 3. Compile an XPath that selects namespace nodes (e.g. all xmlns declarations)
        //    The expression "namespace::*" is the standard XPath for “all namespaces”.
        IXPathExpression expr = doc.CreateExpression("namespace::*", nsResolver);

        // 4. Evaluate the expression – ask for the result type that returns nodes.
        //    XPathResultType.Any is safe; the returned objects will be IXPathNamespace.
        var result = expr.Evaluate(doc.DocumentElement,
                                   XPathResultType.Any,   // any node type
                                   null);

        // 5. Iterate over the returned nodes (they are IXPathNamespace objects)
        foreach (var item in result)
        {
            var nsNode = (IXPathNamespace)item;
            Console.WriteLine($"Namespace found on element <{nsNode.OwnerElement.TagName}>");
        }
    }
}
