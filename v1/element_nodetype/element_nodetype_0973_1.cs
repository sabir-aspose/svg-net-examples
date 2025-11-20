using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with a real path or SVG string)
        var document = new SvgDocument();
        document.Load(@"sample.svg");

        // Get the root <svg> element
        Element root = document.RootElement;

        // Print the node type code of the root element
        Console.WriteLine($"Root element name : {root.NodeName}");
        Console.WriteLine($"Root element type : {root.NodeType}");   // ← Element.NodeType

        // Iterate over child nodes and show their types
        foreach (Node child in root.ChildNodes)
        {
            // All children are also Elements in a typical SVG,
            // but we can still read the NodeType property.
            Console.WriteLine($"{child.NodeName} – type {((Element)child).NodeType}");
        }
    }
}
