using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    // 1️⃣  Create a custom filter that accepts only <rect> elements
    class RectOnlyFilter : NodeFilter
    {
        public override short AcceptNode(Node n)
        {
            // NodeName gives the element name (e.g., "rect", "circle", …)
            return n.NodeName == "rect"
                ? FILTER_ACCEPT          // keep the node
                : FILTER_REJECT;        // discard the node (and its subtree)
        }
    }

    static void Main()
    {
        // 2️⃣ Load an SVG document
        var doc = new SvgDocument("sample.svg");

        // 3️⃣ Create a TreeWalker that starts at the document root and uses our filter
        TreeWalker walker = doc.CreateTreeWalker(
            doc.RootElement,          // start node
            NodeFilter.FILTER_ACCEPT, // what to do with nodes that pass the filter
            new RectOnlyFilter());    // our custom filter instance

        // 4️⃣ Walk through the filtered nodes
        while (walker.NextNode() != null)
        {
            Node current = walker.CurrentNode;   // the node that passed the filter
            // Do something with the <rect> element, e.g., print its id
            System.Console.WriteLine($"Rect id: {current.GetAttribute("id")}");
        }
    }
}
