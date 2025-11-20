using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal.Filters;

class RectOnlyFilter : NodeFilter               // inherit the abstract class that implements INodeFilter
{
    // Accept only <rect> elements, reject everything else
    public override short AcceptNode(Node n)
    {
        // Element nodes have a TagName (e.g., "rect", "circle")
        return n is Element elem && elem.TagName.Equals("rect", System.StringComparison.OrdinalIgnoreCase)
               ? FILTER_ACCEPT
               : FILTER_REJECT;
    }
}

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");
        var root = doc.RootElement;               // Node that starts the traversal

        // Create the filter
        INodeFilter filter = new RectOnlyFilter();

        // Example of using the filter directly (normally TreeWalker/NodeIterator would call it)
        foreach (Node child in root.ChildNodes)
        {
            short result = filter.AcceptNode(child);
            if (result == NodeFilter.FILTER_ACCEPT)
                System.Console.WriteLine($"Accepted node: <{((Element)child).TagName}>");
        }
    }
}
