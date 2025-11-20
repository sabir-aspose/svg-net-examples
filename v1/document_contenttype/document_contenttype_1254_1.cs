using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an existing SVG file into an Aspose.Svg Document
        string svgPath = @"C:\Temp\sample.svg";
        Document doc = new Document(svgPath);

        // Retrieve the content type (MIME type) of the document
        string mime = doc.ContentType;   // e.g. "image/svg+xml"

        // Output the result
        Console.WriteLine($"The SVG document's content type is: {mime}");
    }
}
