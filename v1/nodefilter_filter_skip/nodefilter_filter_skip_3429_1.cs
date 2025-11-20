using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class SkipGroupFilter : NodeFilter
{
    // Called by the iterator / walker for every visited node
    public override short AcceptNode(Node node)
    {
        // Skip only <g> elements – they will not be returned,
        // but their children will still be traversed.
        return node.NodeName.Equals("g", StringComparison.OrdinalIgnoreCase)
               ? FILTER_SKIP          // ← hide the <g> node itself
               : FILTER_ACCEPT;      // ← everything else is returned
    }
}

class Program
{
    static void Main()
    {
        // Load an SVG document
        SvgDocument doc = new SvgDocument("sample.svg");

        // Create a NodeIterator that starts at the document root,
        // shows all node types, and uses our custom filter.
        NodeIterator iterator = doc.CreateNodeIterator(
            doc.Root,                     // root of traversal
            NodeFilter.SHOW_ALL,          // whatToShow – all nodes
            new SkipGroupFilter(),        // our filter
            false);                       // entityReferenceExpansion (not used here)

        // Walk through the document
        Node current;
        while ((current = iterator.NextNode()) != null)
        {
            Console.WriteLine($"{current.NodeName} (id={current.Id})");
        }
    }
}
