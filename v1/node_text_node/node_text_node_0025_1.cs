using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (replace with your own file path)
        var doc = new SVGDocument("sample.svg");

        // 2. Get the root <svg> element
        var root = doc.DocumentElement;

        // 3. Iterate over its child nodes
        foreach (Node child in root.ChildNodes)
        {
            // 4. Identify text nodes using the TEXT_NODE constant
            if (child.NodeType == Node.TEXT_NODE)
            {
                // 5. Output the text contained in the node
                Console.WriteLine("Text node value: " + child.NodeValue);
            }
        }
    }
}
