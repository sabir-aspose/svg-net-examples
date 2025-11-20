using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file – the constructor parses the file.
        Document svgDoc = new Document("sample.svg");

        // Subscribe to the OnLoadedData event.
        svgDoc.OnLoadedData += (sender, args) =>
        {
            Console.WriteLine("OnLoadedData event fired – SVG data is now available.");
        };

        // Any further processing can be done here.
        // For demonstration we just write the document size.
        Console.WriteLine($"Document size: {svgDoc.Width} × {svgDoc.Height}");
    }
}
