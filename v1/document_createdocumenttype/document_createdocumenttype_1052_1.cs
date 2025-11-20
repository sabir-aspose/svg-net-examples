using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (the implementation can be obtained from any existing document)
        Document emptyDoc = new Document();                     // creates a blank DOM
        IDOMImplementation impl = emptyDoc.Implementation;    // DOMImplementation interface

        // 2. Build a DocumentType node (<!DOCTYPE svg PUBLIC "...">)
        DocumentType doctype = impl.CreateDocumentType(
            qualifiedName: "svg",
            publicId: "-//W3C//DTD SVG 1.1//EN",
            systemId: "http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd",
            internalSubset: null);

        // 3. Create the actual SVG document, supplying the doctype
        Document svgDoc = impl.CreateDocument(
            namespaceURI: "http://www.w3.org/2000/svg",
            qualifiedName: "svg",
            doctype: doctype);

        // 4. (Optional) Add a simple rectangle so the file is not empty
        Element rect = svgDoc.CreateElementNS(
            "http://www.w3.org/2000/svg", "rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "steelblue");
        svgDoc.DocumentElement.AppendChild(rect);

        // 5. Save the SVG file – the DOCTYPE will be written automatically
        svgDoc.Save("example.svg");
    }
}
