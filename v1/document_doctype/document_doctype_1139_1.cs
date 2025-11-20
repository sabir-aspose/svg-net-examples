using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        Document svgDoc = new Document();

        // 2. Build a DocumentType node for SVG 1.1
        DocumentType doctype = svgDoc.CreateDocumentType(
            name: "svg",
            publicId: "-//W3C//DTD SVG 1.1//EN",
            systemId: "http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd",
            internalSubset: null);

        // 3. Insert the doctype before the root element (the <svg> element)
        //    If the document has no root yet, InsertBefore will still attach the doctype.
        svgDoc.InsertBefore(doctype, svgDoc.DocumentElement);

        // 4. Access the Doctype via the read‑only property
        DocumentType attachedDoctype = svgDoc.Doctype;

        // 5. Print some DTD information
        Console.WriteLine($"Doctype name   : {attachedDoctype.Name}");
        Console.WriteLine($"Public ID      : {attachedDoctype.PublicId}");
        Console.WriteLine($"System ID      : {attachedDoctype.SystemId}");
    }
}
