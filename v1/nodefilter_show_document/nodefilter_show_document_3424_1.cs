using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        // Load a simple SVG file – the root of the DOM tree is a Document node.
        var doc = new SvgDocument("sample.svg");

        // Create a custom filter that accepts only nodes allowed by the mask.
        var filter = new ShowDocumentOnlyFilter();

        // Build a TreeWalker that starts at the document root.
        // The what‑to‑show mask uses SHOW_DOCUMENT so only the Document node is visited.
        var walker = new TreeWalker(
            root: doc,
            whatToShow: NodeFilter.SHOW_DOCUMENT,
            filter: filter,
            expandEntityReferences: false);

        // The first (and only) node returned is the Document itself.
        Node current = walker.CurrentNode;
        Console.WriteLine($"Node type: {current.NodeName}");   // → "#document"
    }
}

// ---------------------------------------------------------------------
// Simple filter that respects the what‑to‑show mask passed to TreeWalker.
// ---------------------------------------------------------------------
class ShowDocumentOnlyFilter : NodeFilter
{
    // The traversal engine calls AcceptNode for every candidate node.
    // We simply return FILTER_ACCEPT for Document nodes, otherwise FILTER_REJECT.
    public override short AcceptNode(Node node)
    {
        // Document nodes have the name "#document" in Aspose.SVG.
        return node.NodeName == "#document"
            ? NodeFilter.FILTER_ACCEPT
            : NodeFilter.FILTER_REJECT;
    }
}
