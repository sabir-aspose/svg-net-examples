using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid SVG file)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Get the first two <rect> elements (or any two elements you like)
        // For the purpose of the demo we assume the document contains at least two.
        Node firstRect  = doc.RootElement.GetElementsByTagName("rect")[0];
        Node secondRect = doc.RootElement.GetElementsByTagName("rect")[1];

        // 1. Compare two different nodes – they are not equal
        bool areDifferent = firstRect.IsEqualNode(secondRect);
        Console.WriteLine($"firstRect == secondRect ? {areDifferent}");   // Expected: False

        // 2. Clone a node and compare the clone with the original.
        // CloneNode(true) creates a deep copy (all children/attributes).
        Node clone = firstRect.CloneNode(true);
        bool areEqual = firstRect.IsEqualNode(clone);
        Console.WriteLine($"firstRect == clone ? {areEqual}");           // Expected: True

        // 3. Show that reference‑equality is different
        bool sameReference = firstRect.IsSameNode(clone);
        Console.WriteLine($"firstRect is same object as clone ? {sameReference}"); // Expected: False
    }
}
