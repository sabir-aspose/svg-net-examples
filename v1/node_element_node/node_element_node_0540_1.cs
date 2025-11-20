using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // Walk through all nodes in document order
        var iterator = doc.CreateNodeIterator(doc, NodeFilter.SHOW_ALL, null);
        for (Node n = iterator.NextNode(); n != null; n = iterator.NextNode())
        {
            // 1 is the standard value for ELEMENT_NODE (the constant itself is not listed in the docs)
            if (n.NodeType == 1) // element node
                Console.WriteLine($"Element: <{n.NodeName}>");
        }
    }
}
