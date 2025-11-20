using System;
using Aspose.Svg;               // Core Aspose.SVG namespace
using Aspose.Svg.Dom;           // Node, SvgDocument, etc.
using Aspose.Svg.Collections;  // NodeList

class Program
{
    static void Main()
    {
        // Load an SVG file – the document itself is a Node (the root of the DOM tree)
        var svgDoc = new SvgDocument("sample.svg");
        Node root = svgDoc.RootElement;   // root of the SVG DOM

        // 1. Base URI of the document
        Console.WriteLine($"Document base URI: {root.BaseURI}");

        // 2. First and last child shortcuts
        Console.WriteLine($"First child type:  {root.FirstChild?.GetType().Name ?? "none"}");
        Console.WriteLine($"Last  child type:  {root.LastChild?.GetType().Name  ?? "none"}");

        // 3. Iterate over all direct children using ChildNodes (NodeList implements IEnumerable<Node>)
        Console.WriteLine("\nDirect children:");
        foreach (Node child in root.ChildNodes)
        {
            Console.WriteLine($" - {child.GetType().Name}");
        }
    }
}
