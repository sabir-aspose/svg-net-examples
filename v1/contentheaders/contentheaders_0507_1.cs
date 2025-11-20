using System;
using Aspose.Svg;                     // core namespace
using Aspose.Svg.Net;                // Content, ContentHeaders
using Aspose.Svg.Net.Headers;        // ContentTypeHeaderValue, MimeType

class Program
{
    static void Main()
    {
        // Create a ContentHeaders collection
        ContentHeaders headers = new ContentHeaders();

        // Add a Content‑Type header (the indexer works like a dictionary)
        headers["Content-Type"] = "image/svg+xml";

        // Retrieve the strongly‑typed Content‑Type header
        ContentTypeHeaderValue ct = headers.ContentType;

        // The MediaType property holds the MIME type string
        Console.WriteLine($"Content‑Type: {ct.MediaType}");

        // (Optional) attach the headers to a Content object
        Content svgContent = new Content();   // represents SVG payload
        svgContent.Headers = headers;

        // Save the SVG (the content itself is empty here, just for demo)
        svgContent.Save("empty.svg");
    }
}
