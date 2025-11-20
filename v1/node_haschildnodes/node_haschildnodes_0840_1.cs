using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid SVG file).
        SvgDocument doc = new SvgDocument("sample.svg");

        // The document’s root element is also a Node.
        Node rootNode = doc.RootElement;

        // Ask the node whether it has any children.
        bool hasChildren = rootNode.HasChildNodes();

        Console.WriteLine($"Root element has children: {hasChildren}");
    }
}
