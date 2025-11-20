using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (any SVG that contains a <!DOCTYPE …> declaration)
        var doc = new Document("sample.svg");

        // Get the DocumentType node from the document
        DocumentType doctype = doc.Doctype;

        // If the document has a DOCTYPE, read its NodeType code
        if (doctype != null)
        {
            ushort typeCode = doctype.NodeType;   // ← the property we are interested in
            Console.WriteLine($"DocumentType.NodeType = {typeCode}");
        }
        else
        {
            Console.WriteLine("The SVG does not contain a DOCTYPE declaration.");
        }
    }
}
