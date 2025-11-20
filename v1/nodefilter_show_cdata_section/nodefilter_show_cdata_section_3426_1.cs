using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    // Simple filter that accepts everything the traversal mask already selected.
    class AcceptAllFilter : INodeFilter
    {
        public short AcceptNode(Node node) => NodeFilter.FILTER_ACCEPT;
    }

    static void Main()
    {
        // Load an SVG document that contains a CDATA section.
        var doc = new SVGDocument("sample.svg");

        // The root element will be the starting point of the walk.
        Node root = doc.DocumentElement;

        // Create a TreeWalker that shows only CDATA‑section nodes.
        // The second argument is the "what‑to‑show" mask.
        TreeWalker walker = new TreeWalker(
            root,
            NodeFilter.SHOW_CDATA_SECTION,   // <-- show only CDATA sections
            new AcceptAllFilter(),           // optional user filter
            false);                          // expand entity references (not needed here)

        // Walk through the selected nodes.
        for (Node cur = walker.CurrentNode; cur != null; cur = walker.NextNode())
        {
            Console.WriteLine("Found CDATA: " + cur.NodeValue);
        }
    }
}
