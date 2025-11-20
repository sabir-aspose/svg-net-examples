using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file (any SVG will do)
        Document svgDoc = new Document("sample.svg");

        // 2. Read the existing DTD (if any)
        DocumentType? existingDoctype = svgDoc.Doctype;
        if (existingDoctype != null)
        {
            Console.WriteLine($"Current DTD name: {existingDoctype.Name}");
            Console.WriteLine($"Internal subset: {existingDoctype.InternalSubset}");
        }

        // 3. Create a new DocumentType (DTD) for a new document
        //    name      = qualified name of the root element (svg)
        //    publicId  = PUBLIC identifier (optional, can be empty)
        //    systemId  = SYSTEM identifier (optional, can be empty)
        //    internalSubset = any internal DTD declarations (optional)
        DocumentType newDoctype = svgDoc.CreateDocumentType(
            name: "svg",
            publicId: "-//W3C//DTD SVG 1.1//EN",
            systemId: "http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd",
            internalSubset: null);

        // 4. Insert the new DTD before the document element.
        //    (InsertBefore is defined on Node – all DOM nodes inherit it.)
        svgDoc.InsertBefore(newDoctype, svgDoc.DocumentElement);

        // 5. Verify that the new DTD is now attached
        Console.WriteLine($"New DTD attached: {svgDoc.Doctype?.Name}");
    }
}
