using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Dom;           // DOM classes (Document, DocumentType)

class Program
{
    static void Main()
    {
        // Load an existing SVG file (replace with your own path)
        var doc = new Document("sample.svg");

        // Get the DocumentType object attached to the document
        DocumentType doctype = doc.Doctype;

        // Print the DTD name – may be null if the SVG has no <!DOCTYPE>
        Console.WriteLine("DTD name: " + (doctype?.Name ?? "none"));
    }
}
