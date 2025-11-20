using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Obtain a DOMImplementation object.
        //    Every Document instance exposes its implementation.
        Document dummy = new Document();                 // just to get the implementation
        IDOMImplementation impl = dummy.Implementation; // IDOMImplementation

        // 2. (Optional) create a DOCTYPE for SVG – can be null if you don’t need it.
        DocumentType doctype = impl.CreateDocumentType(
            qualifiedName: "svg",
            publicId: "-//W3C//DTD SVG 1.1//EN",
            systemId: "http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd");

        // 3. Create the SVG document with its root <svg> element.
        Document svgDoc = impl.CreateDocument(
            namespaceURI: "http://www.w3.org/2000/svg",
            qualifiedName: "svg",
            doctype: doctype);

        // 4. Add a simple rectangle to the document.
        Element rect = svgDoc.CreateElementNS(
            "http://www.w3.org/2000/svg", "rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "steelblue");

        // Append the rectangle to the root <svg> element.
        svgDoc.DocumentElement.AppendChild(rect);

        // 5. Save the SVG to a file.
        svgDoc.Save("example.svg");
        Console.WriteLine("SVG file created: example.svg");
    }
}
