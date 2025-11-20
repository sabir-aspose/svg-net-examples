using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG file that contains a DTD with a notation declaration.
        // (Replace "sample.svg" with the path to your file.)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Walk through the immediate children of the document.
        foreach (Node child in doc.ChildNodes)
        {
            // Check whether the node is a notation node.
            if (child.NodeType == Node.NOTATION_NODE)
            {
                // Safe cast – we now have a Notation object.
                Notation notation = (Notation)child;

                // Example of using a property that is guaranteed by the context:
                // LocalName returns the local part of the qualified name.
                Console.WriteLine($"Found notation: {notation.LocalName}");
            }
        }
    }
}
