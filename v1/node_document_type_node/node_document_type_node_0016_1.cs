using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with a real file path)
        var doc = new Document("sample.svg");

        // Iterate over the direct children of the document node
        foreach (Node child in doc.ChildNodes)
        {
            // 1) Detect by the NodeType property (the constant value is defined by the DOM spec)
            bool isDoctypeByType = child.NodeType == (ushort)Node.DOCUMENT_TYPE_NODE;

            // 2) Detect by C# type‑checking – no need to know the numeric constant
            bool isDoctypeByCast = child is DocumentType;

            Console.WriteLine($"Node name: {child.NodeName}");
            Console.WriteLine($"  NodeType value: {child.NodeType}");
            Console.WriteLine($"  Detected as DocumentType?  By type = {isDoctypeByType}, By cast = {isDoctypeByCast}");
        }
    }
}
