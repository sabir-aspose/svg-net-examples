using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file into a Document object.
        // (The exact overload may differ – the idea is to obtain a Document instance.)
        Document svgDoc = new Document("sample.svg");

        // Retrieve the node‑type code.
        ushort typeCode = svgDoc.NodeType;

        // The SVG DOM defines 9 as the code for a Document node.
        // (You can compare with the constant you need or just log the value.)
        Console.WriteLine($"Document.NodeType = {typeCode}");

        // Simple check – is this a Document node?
        if (typeCode == 9)   // 9 = DOCUMENT_NODE in the SVG DOM spec
        {
            Console.WriteLine("The object is a Document node.");
        }
    }
}
