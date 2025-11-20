using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with your own file)
        var svgDoc = new SVGDocument("sample.svg");

        // Create a TreeWalker that is allowed to visit Notation nodes.
        // SHOW_NOTATION makes the walker return a Notation node as the first item
        // if the document actually contains one.
        var walker = svgDoc.CreateTreeWalker(
            svgDoc,                     // root of the walk
            NodeFilter.SHOW_NOTATION,  // what node types to expose
            null,                       // no custom filter
            false);                     // entity reference expansion not needed

        // Move to the first node that the walker can see
        var current = walker.CurrentNode as Notation;

        if (current != null)
        {
            // ----- Using Notation.NodeType -----
            ushort typeCode = current.NodeType;          // ← the node‑type code
            Console.WriteLine($"NodeType = {typeCode}");

            // Compare with the constant that represents a notation node
            if (typeCode == Node.NOTATION_NODE)
            {
                Console.WriteLine("The node is a NOTATION node.");
                Console.WriteLine($"Notation name: {current.NodeName}");
            }
        }
        else
        {
            Console.WriteLine("No notation node found in the document.");
        }
    }
}
