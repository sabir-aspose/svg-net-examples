using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any simple file will do)
        var doc = new SvgDocument("sample.svg");

        // 2. Create a DocumentFragment and put a <g> element inside it
        var fragment = doc.CreateDocumentFragment();
        var group = doc.CreateElement("g");
        fragment.AppendChild(group);

        // 3. Attach the fragment to the SVG root so it becomes part of the tree
        doc.RootElement.AppendChild(fragment);

        // 4. Define a filter that accepts only DocumentFragment nodes
        var filter = new DocumentFragmentFilter();

        // 5. Build a TreeWalker that will walk the whole document
        //    – the what‑to‑show mask includes SHOW_DOCUMENT_FRAGMENT
        var walker = new TreeWalker(
            root: doc,                                   // start at the document node
            whatToShow: NodeFilter.SHOW_DOCUMENT_FRAGMENT, // ask for DocumentFragment nodes
            filter: filter);                             // our custom filter

        // 6. Walk the tree and print the found fragments
        for (Node n = walker.CurrentNode; n != null; n = walker.NextNode())
        {
            Console.WriteLine($"Found a DocumentFragment: {n.GetType().Name}");
        }
    }
}

// ------------------------------------------------------------------
// Custom filter – inherits from the abstract NodeFilter class
// ------------------------------------------------------------------
class DocumentFragmentFilter : NodeFilter
{
    // Accept only DocumentFragment nodes; reject everything else
    public override short AcceptNode(Node node)
    {
        // NodeType is defined in the DOM hierarchy (Element, Text, DocumentFragment, …)
        // Here we compare it with the built‑in enum value.
        return node.NodeType == NodeType.DocumentFragment
               ? FILTER_ACCEPT
               : FILTER_REJECT;
    }
}
