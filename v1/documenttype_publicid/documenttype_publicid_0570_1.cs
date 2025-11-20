using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        Document doc = new Document();

        // 2. Build a DocumentType node with a public identifier.
        //    name      = "svg"
        //    publicId  = "-//W3C//DTD SVG 1.1//EN"
        //    systemId  = "http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd"
        //    internalSubset = null (not needed here)
        DocumentType doctype = doc.CreateDocumentType(
            "svg",
            "-//W3C//DTD SVG 1.1//EN",
            "http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd",
            null);

        // 3. Insert the DocumentType before the root element (or as the first child).
        //    If the document has no root yet, AppendChild works as well.
        doc.InsertBefore(doctype, doc.DocumentElement);

        // 4. Access the public identifier via the Doctype property.
        Console.WriteLine("Public identifier: " + doc.Doctype.PublicId);
        // Output: Public identifier: -//W3C//DTD SVG 1.1//EN
    }
}
