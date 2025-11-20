using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace the path with your own file)
        var doc = new SVGDocument("sample.svg");

        // Get all <rect> elements – GetElementsByTagName returns a NodeList
        NodeList rectList = doc.GetElementsByTagName("rect");

        // 1. Use the Length property to know how many nodes we have
        Console.WriteLine($"Number of <rect> elements: {rectList.Length}");

        // 2. Access a single node by index using the Item indexer
        //    (here we read the first rectangle, if any)
        if (rectList.Length > 0)
        {
            Node firstRect = rectList[0];          // <-- NodeList.Item
            Console.WriteLine($"First <rect> node name: {firstRect.NodeName}");
        }

        // 3. Iterate with a classic for‑loop using the indexer
        for (int i = 0; i < rectList.Length; i++)
        {
            Node rect = rectList[i];               // <-- NodeList.Item
            Console.WriteLine($"Rect #{i} – type: {rect.NodeType}");
        }

        // 4. The same can be done with foreach because NodeList implements IEnumerable<Node>
        foreach (Node rect in rectList)
        {
            Console.WriteLine($"[foreach] {rect.NodeName}");
        }
    }
}
