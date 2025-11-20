using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;
using Aspose.Svg.Dom.Traversal.Filters;

class ShowProcessingInstructions
{
    // Custom filter – inherits from NodeFilter and implements AcceptNode
    private class PiOnlyFilter : NodeFilter
    {
        // Accept only nodes whose type is PROCESSING_INSTRUCTION_NODE
        public override short AcceptNode(Node node)
        {
            return node.NodeType == Node.PROCESSING_INSTRUCTION_NODE
                ? FILTER_ACCEPT          // keep the node
                : FILTER_REJECT;         // discard everything else
        }
    }

    static void Main()
    {
        // 1️⃣ Load an SVG document (replace with your own file)
        var doc = new SVGDocument(@"sample.svg");

        // 2️⃣ Create a traversal object (TreeWalker) that starts at the document root
        //    and is instructed to show only processing‑instruction nodes.
        var walker = doc.CreateTreeWalker(
            doc,                                 // root node
            NodeFilter.SHOW_PROCESSING_INSTRUCTION, // what node types to consider
            new PiOnlyFilter(),                  // our custom filter
            false);                              // entityReferenceExpansion (not used here)

        // 3️⃣ Walk through the tree and print each processing‑instruction node
        for (Node pi = walker.CurrentNode; pi != null; pi = walker.NextNode())
        {
            // The node is a processing‑instruction, so we can safely cast
            var procInst = (ProcessingInstruction)pi;
            Console.WriteLine($"Target: {procInst.Target}, Data: {procInst.Data}");
        }
    }
}
