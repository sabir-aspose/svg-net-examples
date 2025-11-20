using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file into a Document object.
        //    (The Document(string) ctor is the usual way to create a document from a file.)
        Document svgDoc = new Document("sample.svg");

        // 2. Get the first element child of the document.
        Element firstElement = svgDoc.FirstElementChild;

        // 3. Use the result.
        if (firstElement != null)
        {
            // The document has at least one element child.
            Console.WriteLine("First element node found.");
            // You can now work with 'firstElement' (e.g., inspect its attributes, children, etc.).
        }
        else
        {
            Console.WriteLine("The document contains no element children.");
        }
    }
}
