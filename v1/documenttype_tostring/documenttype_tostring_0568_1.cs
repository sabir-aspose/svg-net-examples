using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        Document svgDoc = new Document();

        // 2. Build a DocumentType node (<!DOCTYPE svg ...>).
        DocumentType doctype = svgDoc.CreateDocumentType(
            name: "svg",
            publicId: "-//W3C//DTD SVG 1.1//EN",
            systemId: "http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd",
            internalSubset: null);

        // 3. Get the string representation of the DocumentType.
        string dtString = doctype.ToString();

        // 4. Output it.
        Console.WriteLine("DocumentType string:");
        Console.WriteLine(dtString);
    }
}
