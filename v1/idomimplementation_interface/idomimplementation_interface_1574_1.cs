using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1️⃣ Obtain a DOMImplementation instance.
        // In Aspose.SVG the Document class implements IDOMImplementation,
        // so we can use a temporary Document to reach the implementation.
        IDOMImplementation domImpl = new Document().Implementation;

        // 2️⃣ Create a DocumentType node for an SVG document.
        DocumentType svgDoctype = domImpl.CreateDocumentType(
            qualifiedName: "svg",
            publicId: "-//W3C//DTD SVG 1.1//EN",
            systemId: "http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd");

        // 3️⃣ Build a new SVG document with <svg> as the root element.
        Document svgDoc = domImpl.CreateDocument(
            namespaceUri: "http://www.w3.org/2000/svg",
            qualifiedName: "svg",
            doctype: svgDoctype);

        // (Optional) Create a simple HTML document.
        Document htmlDoc = domImpl.CreateHTMLDocument("Demo page");

        // 4️⃣ Save the generated files.
        svgDoc.Save("generated.svg");
        htmlDoc.Save("demo.html");

        Console.WriteLine("Documents created successfully.");
    }
}
