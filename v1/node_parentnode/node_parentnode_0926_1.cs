using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("example.svg");

        // Find the first <circle> element in the document
        var circle = doc.GetElementsByTagName("circle")[0];

        // Get its parent node (should be the <svg> root element)
        Node parent = circle.ParentNode;

        Console.WriteLine($"Circle's parent node type: {parent?.GetType().Name}");
        Console.WriteLine($"Parent element name: {(parent as Element)?.TagName}");

        // Demonstrate walking up the tree manually
        while (parent != null)
        {
            Console.WriteLine($"Node: {parent.GetType().Name}");
            parent = parent.ParentNode;   // move one level up
        }
    }
}
