using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        Document svgDoc = new Document();

        // 2. Define an internal subset (a tiny DTD fragment).
        string internalDtd = "<!ELEMENT svg (title?, desc?, g*)>";

        // 3. Create a DocumentType node that includes the internal subset.
        DocumentType doctype = svgDoc.CreateDocumentType(
            name: "svg",          // qualified name of the root element
            publicId: null,       // no PUBLIC identifier
            systemId: null,       // no SYSTEM identifier
            internalSubset: internalDtd);

        // (Optional) Insert the doctype into the document tree.
        // The InsertBefore method can be used, but for this demo we only need the object.

        // 4. Read back the internal subset via the property.
        string retrievedSubset = doctype.InternalSubset;

        Console.WriteLine("Internal subset stored in DocumentType:");
        Console.WriteLine(retrievedSubset ?? "(none)");
    }
}
