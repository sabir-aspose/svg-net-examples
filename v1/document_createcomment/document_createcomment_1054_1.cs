using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Obtain a DOMImplementation from the library
        IDOMImplementation impl = new DOMImplementation();

        // 2. Create a new empty SVG document (no doctype needed here)
        Document doc = impl.CreateDocument(
            "http://www.w3.org/2000/svg",   // namespace URI
            "svg",                         // qualified name of the root element
            null);                         // no DocumentType

        // 3. Create a comment node
        Comment comment = doc.CreateComment("Created with Aspose.SVG – do not edit manually");

        // 4. Insert the comment before the root <svg> element
        //    (InsertBefore is mentioned in the API docs as a way to place nodes)
        doc.InsertBefore(comment, doc.DocumentElement);

        // 5. Save the SVG to a file – the comment will appear at the top of the file
        doc.Save("output.svg");
        Console.WriteLine("SVG with comment saved to output.svg");
    }
}
