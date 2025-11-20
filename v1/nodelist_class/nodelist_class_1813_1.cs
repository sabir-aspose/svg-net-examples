using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svgDoc = new SVGDocument("sample.svg");

        // 2. The root element (<svg>) holds a collection of child nodes
        //    (e.g., <g>, <path>, <rect>, …).  Its ChildNodes property returns a NodeList.
        NodeList children = svgDoc.RootElement.ChildNodes;

        // 3. Use the Length property
        Console.WriteLine($"Root has {children.Length} child node(s).");

        // 4. Access a node by index (indexer)
        if (children.Length > 0)
        {
            Node first = children[0];               // same as children.Item(0)
            Console.WriteLine($"First node name: {first.NodeName}");
        }

        // 5. Iterate with foreach (uses GetEnumerator internally)
        Console.WriteLine("All child node names:");
        foreach (Node node in children)
        {
            Console.WriteLine($" - {node.NodeName} (type {node.NodeType})");
        }
    }
}
