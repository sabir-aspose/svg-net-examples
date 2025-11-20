using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");   // <-- any valid SVG file

        // Get the root <svg> element
        Element root = doc.RootElement;           // type: Element (inherits Node)

        // The element’s qualified name
        QualifiedName qName = root.Name;          // property confirmed in context

        // Namespace URI of the qualified name
        string nsUri = qName.NamespaceURI;        // <-- the API we are explaining

        Console.WriteLine($"Root element: {qName.Name}");
        Console.WriteLine($"Namespace URI: {nsUri ?? "(none)"}");

        // The same information can be read directly from the node:
        Console.WriteLine($"Node.NamespaceURI: {root.NamespaceURI ?? "(none)"}");
    }
}
