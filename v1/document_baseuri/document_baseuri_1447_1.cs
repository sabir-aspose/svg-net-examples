using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.Dom;            // DOM classes (Document, etc.)

class Program
{
    static void Main()
    {
        // 1. Load an SVG file into a Document object.
        //    (Any overload that accepts a path/stream works – the example uses the
        //     constructor that takes a file name for brevity.)
        Document doc = new Document("sample.svg");

        // 2. Retrieve the absolute base URI of the loaded document.
        string baseUri = doc.BaseURI;   // <-- Document.BaseURI property

        // 3. Show the result.
        if (baseUri != null)
            Console.WriteLine($"Document base URI: {baseUri}");
        else
            Console.WriteLine("Base URI could not be determined (null).");
    }
}
