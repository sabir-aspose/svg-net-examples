using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.Dom;            // DOM classes (Document, DocumentType)

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        Document doc = new Document();

        // 2. Inspect some document‑level properties.
        Console.WriteLine($"Base URI : {doc.BaseURI}");
        Console.WriteLine($"Charset  : {doc.Charset}");
        Console.WriteLine($"Child elements count : {doc.ChildElementCount}");

        // 3. Create a DOCTYPE node (<!DOCTYPE svg PUBLIC ...>) and attach it.
        DocumentType doctype = doc.CreateDocumentType(
            name: "svg",
            publicId: "-//W3C//DTD SVG 1.1//EN",
            systemId: "http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd",
            internalSubset: null);

        // 4. Insert the DOCTYPE as the first child of the document.
        //    (InsertBefore is a standard DOM method; it exists on Node.)
        doc.InsertBefore(doctype, doc.FirstChild);

        // 5. (Optional) Save the empty document – it will contain only the DOCTYPE.
        doc.Save("empty.svg");
        Console.WriteLine("Document created and saved as empty.svg");
    }
}
