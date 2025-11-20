using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        Document svgDoc = new Document();

        // Build a DocumentType node for an SVG document
        //   name          – the doctype name (e.g. "svg")
        //   publicId      – public identifier (optional)
        //   systemId      – system identifier (optional)
        //   internalSubset– internal DTD subset (optional, can be null)
        //   ownerDocument – the document that will own this node
        DocumentType doctype = new DocumentType(
            name: "svg",
            publicId: "-//W3C//DTD SVG 1.1//EN",
            systemId: "http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd",
            internalSubset: null,
            ownerDocument: svgDoc);

        // Attach the doctype to the document (optional – just for completeness)
        svgDoc.ChildNodes.Append(doctype);

        // Use the inherited NodeName property
        Console.WriteLine($"Document type name: {doctype.NodeName}");
        // Output: Document type name: svg
    }
}
