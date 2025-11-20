using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Get an implementation object.
        //    Document implements IDOMImplementation, so we can use any Document instance.
        Document dummy = new Document();          // just a temporary object
        IDOMImplementation impl = dummy;          // cast to the interface

        // 2. Create an empty DocumentType (<!DOCTYPE svg PUBLIC "...">)
        DocumentType doctype = impl.CreateDocumentType(
            qualifiedName: "svg",
            publicId:      "-//W3C//DTD SVG 1.1//EN",
            systemId:      "http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd");

        // 3. Create a new SVG document that uses the doctype.
        Document svgDoc = impl.CreateDocument(
            namespaceURI:  "http://www.w3.org/2000/svg",
            qualifiedName: "svg",
            doctype:       doctype);

        // 4. (Optional) Add a simple graphic – a red circle.
        var root   = svgDoc.DocumentElement;                     // <svg> element created automatically
        var circle = svgDoc.CreateElementNS(
            "http://www.w3.org/2000/svg", "circle");
        circle.SetAttribute("cx", "50");
        circle.SetAttribute("cy", "50");
        circle.SetAttribute("r",  "40");
        circle.SetAttribute("fill", "red");
        root.AppendChild(circle);

        // 5. Save the SVG file.
        svgDoc.Save("example.svg");
    }
}
