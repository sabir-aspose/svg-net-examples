using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Create a DocumentType with a public and system identifier
        //    (the name must be a qualified name, e.g. "svg:svg")
        DocumentType doctype = doc.CreateDocumentType(
            name: "svg:svg",
            publicId: "-//W3C//DTD SVG 1.1//EN",
            systemId: "http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd",
            internalSubset: null);

        // 3. Access the SystemId property
        Console.WriteLine("DocumentType.SystemId = " + doctype.SystemId);
        // Output: DocumentType.SystemId = http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd

        // (Optional) you could now insert the doctype into the document
        // using InsertBefore/ReplaceChild – not shown here.
    }
}
