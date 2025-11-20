using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class RectOnlyFilter : NodeFilter          // NodeFilter implements INodeFilter
{
    // Keep only <rect> elements, reject everything else
    public override short AcceptNode(Node n)
    {
        // Element nodes have a Name property (e.g., "rect")
        if (n is Element elem && elem.Name.Equals("rect", System.StringComparison.OrdinalIgnoreCase))
            return FILTER_ACCEPT;   // keep this node
        return FILTER_REJECT;       // hide all other nodes
    }
}

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // Create a TreeWalker that starts at the document root
        var traversal = doc.Traversal;
        var walker = traversal.CreateTreeWalker(
            doc.RootElement,               // root of the walk
            NodeFilter.SHOW_ELEMENT,       // what node types to consider
            new RectOnlyFilter(),          // our custom filter
            false);                        // expand entity references (not needed here)

        // Walk through the filtered nodes
        for (Node cur = walker.CurrentNode; cur != null; cur = walker.NextNode())
        {
            // At this point cur is guaranteed to be a <rect> element
            var rect = (Element)cur;
            System.Console.WriteLine($"Rect id='{rect.GetAttribute("id")}'");
        }
    }
}
