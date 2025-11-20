using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (replace the path with your own file)
        Document svgDoc = new Document("example.svg");

        // 2. Get the root <svg> element – it is a Node that also derives from Entity
        Node root = svgDoc.RootElement;

        // 3. Walk through the direct children of the root element
        foreach (Node child in root.ChildNodes)
        {
            // 4. Retrieve the node‑type code via the inherited Entity.NodeType property
            ushort typeCode = child.NodeType;   // <-- Entity.NodeType in action

            // 5. Show the result (you can map the code to a meaningful name if needed)
            Console.WriteLine($"Child node type code: {typeCode}");
        }
    }
}
