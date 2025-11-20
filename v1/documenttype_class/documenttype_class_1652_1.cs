using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        Document doc = new Document();

        // 2. Build a DocumentType (DTD) for SVG 1.1
        //    name      = "svg"
        //    publicId  = "-//W3C//DTD SVG 1.1//EN"
        //    systemId  = "http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd"
        //    internalSubset = null (no internal subset)
        DocumentType dtd = doc.CreateDocumentType(
            name: "svg",
            publicId: "-//W3C//DTD SVG 1.1//EN",
            systemId: "http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd",
            internalSubset: null);

        // 3. Attach the DTD to the document
        //    (the Doctype property is read‑only, so we insert it before the root element)
        Node root = doc.DocumentElement;               // <svg> element (null now)
        doc.InsertBefore(dtd, root);                  // DTD becomes the first child

        // 4. (Optional) Verify the DTD information
        Console.WriteLine($"Doctype name: {dtd.NodeName}");
        Console.WriteLine($"Public ID: {dtd.PublicId}");
        Console.WriteLine($"System ID: {dtd.SystemId}");
        Console.WriteLine($"Node type: {dtd.NodeType}");

        // 5. Save the SVG (it now contains the <!DOCTYPE …> declaration)
        doc.Save("output.svg");
    }
}
