using System;
using System.Collections;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.XPath;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document.
        var doc = new Document("sample.svg");          // any SVG file that contains namespaces

        // 2. Obtain an IXPathEvaluator – the Document itself implements this interface.
        IXPathEvaluator evaluator = (IXPathEvaluator)doc;

        // 3. Create a namespace‑resolver based on the document element (required by the API).
        IXPathNSResolver resolver = evaluator.CreateNSResolver(doc.DocumentElement);

        // 4. XPath that selects *all* namespace nodes in the context of the root element.
        //    The expression "namespace::*" is the standard XPath way to get namespace nodes.
        string xpath = "namespace::*";

        // 5. Evaluate the expression. We ask for any result type (XPathResultType.Any).
        IXPathResult result = evaluator.Evaluate(
                                xpath,
                                doc.DocumentElement,   // context node
                                resolver,
                                XPathResultType.Any,   // let the engine decide the concrete type
                                null);

        // 6. The result can be enumerated; each item is an IXPathNamespace.
        foreach (IXPathNamespace ns in (IEnumerable)result)
        {
            // 7. The element on which this namespace was in scope when the query ran.
            Element owner = ns.OwnerElement;

            // 8. Show the element's name (TagName is a common property of Element in Aspose.SVG).
            Console.WriteLine($"Namespace declared on element: <{owner.TagName}>");
        }
    }
}
