using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal.Filters;   // only needed for the constant SHOW_NOTATION (optional)

class Program
{
    static void Main()
    {
        // Load an SVG document that contains a DTD with notation declarations.
        // (Replace "sample.svg" with the path to your own file.)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Iterate over the top‑level child nodes of the document.
        foreach (Node child in doc.ChildNodes)
        {
            // Check whether the node is a notation node.
            if (child.NodeType == Node.NOTATION_NODE)          // Node.NOTATION_NODE is a const ushort
            {
                // Cast to Notation to gain access to Notation‑specific members.
                Notation notation = (Notation)child;

                // The NodeName property gives the name defined in the DTD.
                Console.WriteLine($"Notation found – Name: {notation.NodeName}");
            }
        }
    }
}
