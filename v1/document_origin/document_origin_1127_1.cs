using System;
using Aspose.Svg.Dom;          // contains Document

class Program
{
    static void Main()
    {
        // Create a new Document instance.
        // (In a real scenario you would usually obtain the Document
        //  by loading an SVG file, e.g. new SvgDocument("file.svg").Document)
        Document doc = new Document();

        // Read the origin of the document.
        string origin = doc.Origin;

        // Display the result.
        Console.WriteLine($"Document origin: \"{origin}\"");
    }
}
