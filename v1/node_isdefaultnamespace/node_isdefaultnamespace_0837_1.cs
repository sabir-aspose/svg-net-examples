using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG that declares a default namespace.
        // <svg xmlns="http://www.w3.org/2000/svg"><rect width="100" height="50"/></svg>
        var doc = new SVGDocument("example.svg");

        // The document element (<svg>) is the root node.
        Node root = doc.DocumentElement;

        // The namespace URI that the root element belongs to.
        string nsUri = root.NamespaceURI;   // → "http://www.w3.org/2000/svg"

        // Ask the node whether this URI is the default namespace.
        bool isDefault = root.IsDefaultNamespace(nsUri);

        Console.WriteLine($"Namespace URI: {nsUri}");
        Console.WriteLine($"Is default namespace? {isDefault}");
    }
}
