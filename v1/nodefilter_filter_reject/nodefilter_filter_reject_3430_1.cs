using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class RejectRectFilter : NodeFilter
{
    // Called by TreeWalker/NodeIterator for each visited node
    public override short AcceptNode(Node n)
    {
        // If the node is an element named "rect" → reject it (and its children)
        if (n is Element elem && elem.TagName.Equals("rect", StringComparison.OrdinalIgnoreCase))
            return NodeFilter.FILTER_REJECT;

        // Otherwise accept the node
        return NodeFilter.FILTER_ACCEPT;
    }
}

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with your own file)
        var doc = new SVGDocument("sample.svg");

        // Create a TreeWalker that starts at the document element,
        // shows all node types, and uses our custom filter.
        ITraversal walker = doc.CreateTreeWalker(
            doc.DocumentElement,          // root of traversal
            NodeFilter.SHOW_ALL,          // what node types to consider
            new RejectRectFilter(),       // our filter implementation
            false);                       // entity reference expansion (not used here)

        // Walk through the tree and print the tag name of each visited node
        for (Node cur = walker.CurrentNode; cur != null; cur = walker.NextNode())
        {
            if (cur is Element e)
                Console.WriteLine($"Visited: <{e.TagName}>");
        }
    }
}
