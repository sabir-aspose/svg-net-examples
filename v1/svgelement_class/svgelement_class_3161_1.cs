using System;
using Aspose.Svg;                     // Core SVG API
using Aspose.Svg.Dom;                 // Document, NodeList, etc.

class Program
{
    static void Main()
    {
        // Load an SVG file
        var doc = new Document("sample.svg");

        // The root <svg> element also derives from SVGElement
        SVGElement root = doc.RootElement as SVGElement;

        Console.WriteLine($"Base URI : {root.BaseURI}");
        Console.WriteLine($"Attributes:");
        foreach (var attr in root.Attributes)
            Console.WriteLine($"  {attr.Name} = {attr.Value}");

        Console.WriteLine($"Child element count : {root.ChildElementCount}");

        // Iterate over all child nodes (elements, text, comments …)
        foreach (var node in root.ChildNodes)
        {
            Console.WriteLine($"Node type {node.NodeType}: {node.NodeName}");
        }
    }
}
