using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // contains Node, Notation, etc.

class Program
{
    static void Main()
    {
        // Load an SVG file – the document builds a DOM tree.
        var svgDoc = new SvgDocument("sample.svg");

        // The root element of an SVG document is a Node.
        Node rootNode = svgDoc.RootElement;   // <-- Node instance

        // Retrieve and display the node name.
        Console.WriteLine($"Root node name: {rootNode.NodeName}");

        // Example of iterating over child nodes and printing their names.
        foreach (Node child in rootNode.ChildNodes)
        {
            Console.WriteLine($"Child node name: {child.NodeName}");
        }
    }
}
