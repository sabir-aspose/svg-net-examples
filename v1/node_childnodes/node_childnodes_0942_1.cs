using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with your own file)
        var doc = new SVGDocument("sample.svg");

        // The document element (<svg>) is the root node
        Node root = doc.DocumentElement;

        // Get the live list of all direct children of the <svg> element
        NodeList children = root.ChildNodes;

        Console.WriteLine($"Root has {children.Count} child node(s):");

        // Iterate through the NodeList
        foreach (Node child in children)
        {
            // Show the node type and, for elements, the tag name
            string info = child.NodeType.ToString();               // Element, Text, Comment, …
            if (child.NodeType == NodeType.Element)
                info += $" (<{((Element)child).TagName}>)";

            Console.WriteLine($" - {info}");
        }
    }
}
