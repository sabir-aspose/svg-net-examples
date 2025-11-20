using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        SvgDocument doc = new SvgDocument("sample.svg");

        // 2. Create a TreeWalker that is limited to comment nodes
        //    – root: the document element
        //    – whatToShow: mask that selects only comment nodes
        //    – filter: null (no extra user‑defined filter)
        TreeWalker walker = new TreeWalker(
            doc.RootElement,                     // start node
            NodeFilter.SHOW_COMMENT,             // mask – show only comments
            null);                               // no custom INodeFilter

        // 3. Walk through the selected nodes
        for (Node cur = walker.CurrentNode; cur != null; cur = walker.NextNode())
        {
            // At this point cur is guaranteed to be a Comment node
            Comment comment = (Comment)cur;
            Console.WriteLine("SVG comment: " + comment.NodeValue);
        }
    }
}
