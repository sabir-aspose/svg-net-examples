using System;
using Aspose.Svg;                 // Core SVG classes
using Aspose.Svg.Dom;            // DOM types (Node, Element, etc.)

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any valid SVG file)
        var doc = new SvgDocument("sample.svg");

        // 2. Get the root <svg> element – it derives from Node
        Element root = doc.RootElement;   // Element is a Node

        // 3. Read the local name (without namespace prefix)
        string localName = root.LocalName;   // Expected: "svg"

        Console.WriteLine($"Root element local name: {localName}");

        // 4. Demonstrate that a non‑element node returns null
        Node textNode = root.FirstChild;     // Usually a Text node
        Console.WriteLine($"Text node local name: {textNode.LocalName ?? "null"}");
    }
}
