using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document.
        SvgDocument doc = new SvgDocument("sample.svg");

        // 2. Obtain a NodeList – here we ask for all <rect> elements.
        //    GetElementsByTagName returns a NodeList.
        NodeList rects = doc.RootElement.GetElementsByTagName("rect");

        // 3. Use Length to know how many <rect> nodes were found.
        int rectCount = rects.Length;
        Console.WriteLine($"Number of <rect> elements: {rectCount}");

        // 4. Access a specific node by index (Item is an indexer property).
        if (rectCount > 0)
        {
            Node firstRect = rects.Item[0];
            Console.WriteLine($"First <rect> node name: {firstRect.NodeName}");
        }

        // 5. Iterate over the whole list (NodeList implements IEnumerable<Node>).
        foreach (Node node in rects)
        {
            Console.WriteLine($"Node: {node.NodeName}");
        }
    }
}
