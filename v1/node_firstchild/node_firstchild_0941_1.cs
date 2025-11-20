using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // The document element (<svg …>) is the root element of the SVG
        Element root = doc.RootElement;

        // Get the first child of the root element
        Node first = root.FirstChild;

        if (first != null)
        {
            Console.WriteLine($"First child node type: {first.NodeType}");
            Console.WriteLine($"First child outer XML: {first.OuterXml}");
        }
        else
        {
            Console.WriteLine("The root element has no children.");
        }
    }
}
