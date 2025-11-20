using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class RectOnlyFilter : NodeFilter
{
    // Accept only <rect> elements, reject everything else
    public override ushort AcceptNode(Node node)
    {
        // The node type for an element is Node.ELEMENT_NODE (value 1)
        if (node.NodeType == Node.ELEMENT_NODE &&
            ((Element)node).TagName.Equals("rect", StringComparison.OrdinalIgnoreCase))
        {
            return FILTER_ACCEPT;   // let the traversal return this node
        }
        return FILTER_REJECT;       // hide the node from the traversal
    }
}

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // Create a TreeWalker that starts at the document element
        // (TreeWalker class is part of Aspose.Svg.Dom.Traversal – assumed to exist)
        var walker = doc.CreateTreeWalker(doc.DocumentElement, NodeFilter.SHOW_ALL, null, false);

        // Attach our custom filter
        ((ITraversal)walker).Filter = new RectOnlyFilter();

        // Walk through the filtered nodes
        for (Node n = walker.CurrentNode; n != null; n = walker.NextNode())
        {
            Console.WriteLine($"Found <rect> with id = '{((Element)n).GetAttribute("id")}'");
        }
    }
}
