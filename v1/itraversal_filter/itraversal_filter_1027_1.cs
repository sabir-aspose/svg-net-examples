using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    // Custom filter – accepts only <circle> elements
    class CircleFilter : NodeFilter
    {
        public override short AcceptNode(Node node)
        {
            // Node is an Element and its tag name is "circle"
            if (node is Element elem && elem.TagName.Equals("circle", StringComparison.OrdinalIgnoreCase))
                return FILTER_ACCEPT;   // keep this node
            return FILTER_REJECT;       // skip everything else
        }
    }

    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Create a TreeWalker that starts at the document element
        //    (whatToShow = NodeFilter.SHOW_ELEMENT = 0x00000001)
        ITraversal walker = doc.CreateTreeWalker(
            doc.RootElement,               // start node
            NodeFilter.SHOW_ELEMENT,       // show only element nodes
            null,                          // no additional filter yet
            false);                        // entity reference expansion not needed

        // 3. Attach our custom filter
        walker.Filter = new CircleFilter();

        // 4. Walk the tree and process accepted nodes
        Node current = walker.CurrentNode;   // starts at the root
        while ((current = walker.NextNode()) != null)
        {
            var elem = (Element)current;
            Console.WriteLine($"Circle found – id: {elem.GetAttribute("id")}");
        }
    }
}
