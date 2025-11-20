using System;
using Aspose.Svg;               // Core Aspose.SVG namespace
using Aspose.Svg.Dom;           // DOM classes (Node, Element, etc.)

class Program
{
    static void Main()
    {
        // Load an SVG file (any valid SVG document)
        SvgDocument doc = new SvgDocument("sample.svg");

        // The document’s root element (<svg …>)
        Element root = doc.DocumentElement;

        // Get the last child of the root element
        Node last = root.LastChild;

        if (last != null)
        {
            // Print the type of the node and its name (e.g., "rect", "#text", etc.)
            Console.WriteLine($"Last child node type : {last.GetType().Name}");
            Console.WriteLine($"Node name            : {last.NodeName}");
        }
        else
        {
            Console.WriteLine("The root element has no child nodes.");
        }
    }
}
