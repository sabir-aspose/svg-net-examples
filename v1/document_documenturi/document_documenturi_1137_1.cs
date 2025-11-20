using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file from disk.
        //    The constructor of Document accepts a file path (URI).
        Document svgDoc = new Document("sample.svg");

        // 2. Retrieve the document’s URI.
        string uri = svgDoc.DocumentURI;

        // 3. Show the result.
        Console.WriteLine($"Document URI: {uri}");

        // 4. (Optional) Access the root element to prove the document is usable.
        Element root = svgDoc.DocumentElement;
        Console.WriteLine($"Root element: <{root.NodeName}>");
    }
}
