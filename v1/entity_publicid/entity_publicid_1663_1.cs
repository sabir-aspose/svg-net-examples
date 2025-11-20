using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document that contains a DOCTYPE with an entity definition.
        // (Replace "sample.svg" with the path to your own file.)
        Document svgDoc = new Document("sample.svg");

        // The DOCTYPE of the document holds the declared entities.
        DocumentType docType = svgDoc.Doctype;

        // Assume the entity we are interested in is named "myEntity".
        // The Entities collection is part of the DocumentType (standard DOM API).
        Entity myEntity = docType.Entities["myEntity"];

        // Read the public identifier – will be null if none was specified.
        string publicId = myEntity?.PublicId;

        Console.WriteLine($"Entity \"myEntity\" public identifier: {publicId ?? "null"}");
    }
}
