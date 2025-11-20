using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class ShowAttributeDemo
{
    static void Main()
    {
        // 1. Load an SVG document.
        var doc = new SVGDocument("sample.svg");

        // 2. Pick an element that has an attribute (e.g. <rect fill="red"/>).
        var rect = (SVGRectElement)doc.GetElementsByTagName("rect")[0];

        // 3. Obtain the attribute node itself.
        //    GetAttributeNodeNS(namespaceUri, localName) is defined in the context.
        Attr fillAttr = rect.GetAttributeNodeNS(null, "fill");

        // 4. Create a filter that simply accepts every node it sees.
        var acceptAll = new AcceptAllFilter();

        // 5. Build a TreeWalker that starts from the attribute node.
        //    - WhatToShow = NodeFilter.SHOW_ATTRIBUTE  → only attribute nodes are presented.
        //    - Filter = acceptAll                     → our custom filter (optional here).
        var walker = new TreeWalker(fillAttr)
        {
            WhatToShow = NodeFilter.SHOW_ATTRIBUTE,
            Filter = acceptAll
        };

        // 6. The attribute node is the first (and only) node returned.
        Node current = walker.CurrentNode;
        Console.WriteLine($"Attribute name: {current.NodeName}");
        Console.WriteLine($"Attribute value: {current.NodeValue}");
    }

    // Simple filter that accepts every node.
    private class AcceptAllFilter : NodeFilter
    {
        public override short AcceptNode(Node node) => FILTER_ACCEPT;
    }
}
