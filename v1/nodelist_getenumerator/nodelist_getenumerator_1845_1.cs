using System;
using System.Collections.Generic;
using Aspose.Svg;                 // Core SVG classes
using Aspose.Svg.Collections;   // NodeList, Node, etc.

class Program
{
    static void Main()
    {
        // Load an SVG file (any valid SVG will do)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Obtain a NodeList – here we ask for all <circle> elements.
        // The GetElementsByTagName method returns a NodeList.
        NodeList circles = doc.GetElementsByTagName("circle");

        // -------------------------------------------------
        // 1. Implicit iteration – foreach uses GetEnumerator()
        // -------------------------------------------------
        Console.WriteLine("Using foreach:");
        foreach (Node node in circles)
        {
            Console.WriteLine($"  {node.NodeName} (id={node.GetAttribute("id")})");
        }

        // -------------------------------------------------
        // 2. Explicit use of GetEnumerator()
        // -------------------------------------------------
        Console.WriteLine("\nUsing GetEnumerator directly:");
        IEnumerator<Node> enumerator = circles.GetEnumerator();

        int index = 0;
        while (enumerator.MoveNext())
        {
            Node cur = enumerator.Current;
            Console.WriteLine($"  [{index}] {cur.NodeName}");
            index++;
        }

        // -------------------------------------------------
        // 3. Random‑access via the indexer (also shown)
        // -------------------------------------------------
        Console.WriteLine("\nRandom access with the indexer:");
        for (int i = 0; i < circles.Length; i++)
        {
            Node cur = circles[i];
            Console.WriteLine($"  ({i}) {cur.NodeName}");
        }
    }
}
