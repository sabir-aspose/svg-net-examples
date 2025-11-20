using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    // Simple filter that accepts every node – the mask (SHOW_TEXT) does the real work
    class AcceptAllFilter : NodeFilter
    {
        public override long AcceptNode(Node node) => FILTER_ACCEPT;
    }

    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");   // <-- any SVG that contains <text> elements

        // 2. Create a TreeWalker that shows only Text nodes
        //    The constructor signature is (rootNode, whatToShowMask, filter)
        var walker = new TreeWalker(
            doc.RootNode,                     // start from the document root
            NodeFilter.SHOW_TEXT,             // ← show only Text nodes
            new AcceptAllFilter());           // filter that accepts everything (mask does the filtering)

        // 3. Walk through the text nodes
        for (Node n = walker.FirstChild(); n != null; n = walker.NextSibling())
        {
            // The node is guaranteed to be a Text node, so we can cast safely
            var textNode = (Text)n;
            Console.WriteLine(textNode.Data);   // prints the textual content of each <text> element
        }
    }
}
