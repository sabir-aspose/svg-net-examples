using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Traversal;   // only needed if you later traverse the tree

class Program
{
    static void Main()
    {
        // 1. Create an empty Document – we only need it to obtain the implementation.
        var dummy = new Document();

        // 2. Get the DOMImplementation object.
        IDOMImplementation impl = dummy.Implementation;

        // 3. Build a DocumentType node (optional, but shows the API).
        DocumentType docType = dummy.CreateDocumentType(
            name: "svg",
            publicId: "-//W3C//DTD SVG 1.1//EN",
            systemId: "http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd",
            internalSubset: null);

        // 4. Create a new SVG document with a <svg> root element.
        Document newDoc = impl.CreateDocument(
            namespaceUri: "http://www.w3.org/2000/svg",
            qualifiedName: "svg",
            doctype: docType);

        // 5. (Optional) Add a simple rectangle to the root.
        var rect = newDoc.CreateElementNS("http://www.w3.org/2000/svg", "rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "steelblue");
        newDoc.DocumentElement.AppendChild(rect);

        // 6. Save the SVG file.
        newDoc.Save("created.svg");
        Console.WriteLine("SVG file created.");
    }
}
